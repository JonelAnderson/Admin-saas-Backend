using DS.Platform.Application.Features.Products.Commands.ChangeState;
using DS.Platform.Application.Features.Products.Commands.Create;
using DS.Platform.Application.Features.Products.Commands.Delete;
using DS.Platform.Application.Features.Products.Commands.Update;
using DS.Platform.Application.Features.Products.Queries.GetAllPaged;
using DS.Platform.Application.Features.Products.Queries.GetById;
using DS.Platform.Application.Features.Products.Queries.GetSelect;
using DS.Platform.Shared.Commons.Bases.Request;
using DS.Platform.Shared.Constants.Permission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DS.Platform.WebApi.Controllers.v1
{
    /// <summary>Catálogo de productos (plataformas que se venden con planes: ERP, Académico, Transporte, API SUNAT…).</summary>
    public class ProductController : BaseApiController<ProductController>
    {
        [Authorize(Policy = Permissions.Products.View)]
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] BaseFiltersRequest baseFiltersRequest)
        {
            var response = await _mediator.Send(new GetAllProductsPagedQuery { BaseFiltersRequest = baseFiltersRequest });
            return Ok(response);
        }

        /// <summary>Catálogo ordenado para pestañas y combos de planes y suscripciones: basta con ver planes o suscripciones.</summary>
        [Authorize]
        [HttpGet("GetSelect")]
        public async Task<IActionResult> GetSelect()
        {
            var response = await _mediator.Send(new GetProductSelectQuery());
            return Ok(response);
        }

        [Authorize(Policy = Permissions.Products.View)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _mediator.Send(new GetProductByIdQuery { Id = id });
            return Ok(response);
        }

        [Authorize(Policy = Permissions.Products.Create)]
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateProductCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [Authorize(Policy = Permissions.Products.Edit)]
        [HttpPut("Update")]
        public async Task<IActionResult> Update(UpdateProductCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [Authorize(Policy = Permissions.Products.ChangeState)]
        [HttpPut("ChangeState/{id:int}")]
        public async Task<IActionResult> ChangeState(int id)
        {
            var response = await _mediator.Send(new ChangeStateProductCommand { Id = id });
            return Ok(response);
        }

        [Authorize(Policy = Permissions.Products.Delete)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _mediator.Send(new DeleteProductCommand { Id = id });
            return Ok(response);
        }
    }
}
