using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DS.Platform.Application.Features.Credentials.Commands.Create;
using DS.Platform.WebApi.Controllers.v1;
using Microsoft.AspNetCore.Mvc;

namespace DS.Platform.Tests.Common
{
    /// <summary>
    /// Contrato HTTP entre el frontend y los controladores. Los casos de uso se prueban por MediatR y se saltan el controlador, que es
    /// donde se enlaza el JSON: así pasó 'POST ApiCredentialDelivery' → 400 "missing required properties instanceId, issuerId" (el frontend
    /// envía <c>{ createApiCredentialDeliveryRequestDto: {...} }</c>, la convención de la consola, y el controlador esperaba el DTO plano).
    /// </summary>
    public class HttpContractTests
    {
        /// <summary>Tipos que reciben el cuerpo de un POST / PUT / PATCH en los controladores v1, con su acción.</summary>
        private static IEnumerable<(string Action, Type Body)> BodyParameters()
        {
            var controllers = typeof(ApiCredentialDeliveryController).Assembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ControllerBase).IsAssignableFrom(t));
            foreach (var controller in controllers)
            {
                foreach (var method in controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    var writes = method.GetCustomAttributes().Any(a => a is HttpPostAttribute or HttpPutAttribute or HttpPatchAttribute);
                    if (!writes)
                    {
                        continue;
                    }
                    foreach (var p in method.GetParameters())
                    {
                        var simple = p.ParameterType == typeof(string) || p.ParameterType.IsPrimitive || p.ParameterType.IsValueType
                                     || p.ParameterType == typeof(CancellationToken) || typeof(Microsoft.AspNetCore.Http.IFormFile).IsAssignableFrom(p.ParameterType);
                        var elsewhere = p.GetCustomAttributes().Any(a => a is FromHeaderAttribute or FromRouteAttribute or FromQueryAttribute);
                        if (!simple && !elsewhere)
                        {
                            yield return ($"{controller.Name}.{method.Name}", p.ParameterType);
                        }
                    }
                }
            }
        }

        private static string? FrontendSrc()
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                var candidate = Path.Combine(dir.FullName, "Admin-saas-Frontend", "src", "app");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }
            return null;
        }

        [Fact]
        public void The_credential_delivery_body_binds_the_way_the_frontend_sends_it()
        {
            const string json = """{"createApiCredentialDeliveryRequestDto":{"instanceId":1,"issuerId":2,"confirmInvalidatePrevious":true}}""";
            var command = JsonSerializer.Deserialize<CreateApiCredentialDeliveryCommand>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));

            Assert.NotNull(command?.CreateApiCredentialDeliveryRequestDto);
            Assert.Equal(1, command!.CreateApiCredentialDeliveryRequestDto!.InstanceId);
            Assert.Equal(2, command.CreateApiCredentialDeliveryRequestDto.IssuerId);
            Assert.True(command.CreateApiCredentialDeliveryRequestDto.ConfirmInvalidatePrevious);
        }

        /// <summary>
        /// Si un servicio del frontend envía <c>{ xxxDto: body }</c>, ninguna acción puede recibir el tipo del DTO suelto: debe recibir el
        /// command que lo contiene (si no, el cuerpo llega sin las propiedades y responde 400). Solo corre con el frontend al lado (en el
        /// repositorio separado de CI no existe y no comprueba nada).
        /// </summary>
        [Fact]
        public void No_action_takes_a_dto_that_the_frontend_wraps_in_an_object()
        {
            var src = FrontendSrc();
            if (src == null)
            {
                return;
            }

            var wrapped = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pattern = new Regex(@"\.(?:post|put|patch)\s*<[^>]*>\s*\([^;]*?,\s*\{\s*([A-Za-z0-9_]+Dto)\s*:\s*[A-Za-z0-9_.]+\s*\}", RegexOptions.Singleline);
            foreach (var file in Directory.EnumerateFiles(src, "*.ts", SearchOption.AllDirectories).Where(f => !f.EndsWith(".spec.ts")))
            {
                foreach (Match m in pattern.Matches(File.ReadAllText(file)))
                {
                    wrapped.Add(m.Groups[1].Value);
                }
            }

            var offenders = BodyParameters()
                .Where(x => wrapped.Contains(x.Body.Name))
                .Select(x => $"{x.Action}({x.Body.Name})")
                .ToList();
            Assert.True(offenders.Count == 0,
                "El frontend envía estos DTO envueltos ({ dto: ... }); la acción debe recibir el command que los contiene: " + string.Join(", ", offenders));
        }
    }
}
