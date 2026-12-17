using DS.Platform.Application.DTOs.Plans.Request;
using DS.Platform.Application.DTOs.Products.Request;
using DS.Platform.Application.Features.Plans.Commands.Create;
using DS.Platform.Application.Features.Products.Commands.ChangeState;
using DS.Platform.Application.Features.Products.Commands.Create;
using DS.Platform.Application.Features.Products.Commands.Delete;
using DS.Platform.Application.Features.Products.Commands.Update;
using DS.Platform.Application.Features.Products.Queries.GetAllPaged;
using DS.Platform.Application.Features.Products.Queries.GetById;
using DS.Platform.Application.Features.Products.Queries.GetSelect;
using DS.Platform.Application.Features.Products.Validators;
using DS.Platform.Application.Features.Subscriptions.Commands.Create;
using DS.Platform.Application.DTOs.Subscriptions.Request;
using DS.Platform.Domain.Entities.Billing;
using DS.Platform.Domain.Entities.Customers;
using DS.Platform.Domain.Enums;
using DS.Platform.Shared.Commons.Bases.Request;
using DS.Platform.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace DS.Platform.Tests.Products
{
    /// <summary>
    /// Catálogo de productos: las categorías de los planes y suscripciones se administran desde la consola. Código único, borrado y
    /// cambio de reglas protegidos cuando ya hay planes, y las banderas del producto mandan en lo que lleva un plan.
    /// </summary>
    public class ProductHandlersTests
    {
        private readonly TestDatabase _database = new();
        private readonly TestCurrentUserService _user = TestCurrentUserService.User("admin");

        private static ProductRequestDto Hotel(string code = "hotel") => new()
        {
            Code = code, Name = "Hoteles", Icon = "icon-home", SortOrder = 5, HasCoreLimits = true,
            CompaniesLabel = "Hoteles", UsersLabel = "Recepcionistas", BranchesLabel = "Habitaciones", AllowsAi = false, ApiMode = ProductApiMode.None
        };

        private async Task<int> CreateAsync(ProductRequestDto dto)
        {
            await using var db = _database.CreateContext(_user);
            var result = await new CreateProductCommandHandler(HandlerKit.UnitOfWork(db, _user), new TestLocalizer())
                .Handle(new CreateProductCommand { ProductRequestDto = dto }, CancellationToken.None);
            Assert.True(result.Succeeded, string.Join(" ", result.Messages));
            return result.Data;
        }

        [Fact]
        public async Task The_database_starts_with_the_four_seeded_products()
        {
            await using var db = _database.CreateContext(_user);
            var result = await new GetProductSelectQueryHandler(HandlerKit.UnitOfWork(db, _user)).Handle(new GetProductSelectQuery(), CancellationToken.None);
            // Orden de las categorías: ERP, Académico, Transporte, API SUNAT.
            Assert.Equal(["erp", "academic", "transport", "api-sunat"], result.Data.Select(p => p.Code));
        }

        [Fact]
        public async Task Create_normalizes_the_code_and_applies_the_defaults()
        {
            var dto = Hotel(" Hotel-PRO ");
            dto.Icon = null;
            dto.CompaniesLabel = " ";
            var id = await CreateAsync(dto);

            await using var db = _database.CreateContext(_user);
            var product = await db.Set<Product>().SingleAsync(p => p.Id == id);
            Assert.Equal(("hotel-pro", "icon-box", "Empresas", true, "admin"), (product.Code, product.Icon, product.CompaniesLabel, product.IsActive, product.CreatedBy));
            Assert.Equal(("Recepcionistas", "Habitaciones"), (product.UsersLabel, product.BranchesLabel));
        }

        [Fact]
        public async Task The_code_is_unique_and_a_deleted_product_frees_it()
        {
            var id = await CreateAsync(Hotel());

            await using (var db = _database.CreateContext(_user))
            {
                var dup = await new CreateProductCommandHandler(HandlerKit.UnitOfWork(db, _user), new TestLocalizer())
                    .Handle(new CreateProductCommand { ProductRequestDto = Hotel(" HOTEL ") }, CancellationToken.None);
                Assert.False(dup.Succeeded);
                Assert.Contains("hotel", string.Join(" ", dup.Messages));

                var delete = await new DeleteProductCommandHandler(HandlerKit.UnitOfWork(db, _user), new TestLocalizer())
                    .Handle(new DeleteProductCommand { Id = id }, CancellationToken.None);
                Assert.True(delete.Succeeded);
            }

            await CreateAsync(Hotel());
        }

        [Fact]
        public async Task Update_changes_the_data_and_keeps_the_code_unique()
        {
            var id = await CreateAsync(Hotel());
            await CreateAsync(Hotel("hostal"));

            await using var db = _database.CreateContext(_user);
            var uow = HandlerKit.UnitOfWork(db, _user);
            var form = new UpdateProductRequestDto { Id = id, Code = "hostal", Name = "Hoteles" };
            var clash = await new UpdateProductCommandHandler(uow, new TestLocalizer()).Handle(new UpdateProductCommand { UpdateProductRequestDto = form }, CancellationToken.None);
            Assert.False(clash.Succeeded);

            form.Code = "hotel";
            form.Name = "Hoteles y hostales";
            form.AllowsAi = true;
            var ok = await new UpdateProductCommandHandler(uow, new TestLocalizer()).Handle(new UpdateProductCommand { UpdateProductRequestDto = form }, CancellationToken.None);
            Assert.True(ok.Succeeded, string.Join(" ", ok.Messages));
            var saved = await db.Set<Product>().SingleAsync(p => p.Id == id);
            Assert.Equal(("Hoteles y hostales", true), (saved.Name, saved.AllowsAi));
        }

        [Fact]
        public async Task A_product_with_plans_cannot_be_deleted_nor_change_its_rules_but_can_be_renamed()
        {
            var id = await CreateAsync(Hotel());
            await using (var db = _database.CreateContext(_user))
            {
                var result = await new CreatePlanCommandHandler(HandlerKit.UnitOfWork(db, _user), new TestLocalizer()).Handle(new CreatePlanCommand
                {
                    PlanRequestDto = new PlanRequestDto { ProductId = id, Code = "H-1", Name = "Hotel 1", MonthlyPrice = 50m, MaxCompanies = 1, MaxUsers = 3, MaxBranches = 40 }
                }, CancellationToken.None);
                Assert.True(result.Succeeded, string.Join(" ", result.Messages));
            }

            await using var check = _database.CreateContext(_user);
            var uow = HandlerKit.UnitOfWork(check, _user);
            var delete = await new DeleteProductCommandHandler(uow, new TestLocalizer()).Handle(new DeleteProductCommand { Id = id }, CancellationToken.None);
            Assert.False(delete.Succeeded);
            Assert.Contains(DeleteProductCommandHandler.InUseMessage, delete.Messages);

            var form = new UpdateProductRequestDto { Id = id, Code = "hotel", Name = "Hoteles", HasCoreLimits = false };
            var rules = await new UpdateProductCommandHandler(uow, new TestLocalizer()).Handle(new UpdateProductCommand { UpdateProductRequestDto = form }, CancellationToken.None);
            Assert.False(rules.Succeeded);
            Assert.Contains(UpdateProductCommandHandler.RulesInUseMessage, rules.Messages);

            form.HasCoreLimits = true;
            form.Name = "Hoteles Perú";
            form.CompaniesLabel = "Hoteles";
            var rename = await new UpdateProductCommandHandler(uow, new TestLocalizer()).Handle(new UpdateProductCommand { UpdateProductRequestDto = form }, CancellationToken.None);
            Assert.True(rename.Succeeded, string.Join(" ", rename.Messages));
        }

        [Fact]
        public async Task The_list_is_ordered_filtered_by_state_and_paged_with_the_plan_count()
        {
            var id = await CreateAsync(Hotel());
            await using var db = _database.CreateContext(_user);
            var uow = HandlerKit.UnitOfWork(db, _user);
            Assert.True((await new ChangeStateProductCommandHandler(uow, new TestLocalizer()).Handle(new ChangeStateProductCommand { Id = id }, CancellationToken.None)).Succeeded);

            var handler = new GetAllProductsPagedQueryHandler(uow, new TestLocalizer());
            var all = await handler.Handle(new GetAllProductsPagedQuery { BaseFiltersRequest = new BaseFiltersRequest { NumPage = 1, NumRecordsPage = 3 } }, CancellationToken.None);
            Assert.Equal((5, 3), (all.TotalRecords, all.Data.Count()));
            Assert.Equal("erp", all.Data.First().Code);

            var inactive = await handler.Handle(new GetAllProductsPagedQuery { BaseFiltersRequest = new BaseFiltersRequest { StateFilter = 0 } }, CancellationToken.None);
            Assert.Equal(["hotel"], inactive.Data.Select(p => p.Code));

            var byId = await new GetProductByIdQueryHandler(uow, new TestLocalizer()).Handle(new GetProductByIdQuery { Id = id }, CancellationToken.None);
            Assert.Equal((false, 0, "Recepcionistas"), (byId.Data.IsActive, byId.Data.PlanCount, byId.Data.UsersLabel));
        }

        [Fact]
        public async Task An_inactive_product_accepts_neither_new_plans_nor_new_subscriptions()
        {
            await using var db = _database.CreateContext(_user);
            var uow = HandlerKit.UnitOfWork(db, _user);
            db.Set<Customer>().Add(new Customer { Id = 1, Ruc = "20100070970", BusinessName = "Alfa", IsActive = true });
            db.Set<Plan>().Add(new Plan { Id = 1, ProductId = KnownProducts.Transport, Code = "T", Name = "T", MonthlyPrice = 10m, IsActive = true });
            await db.SaveChangesAsync();
            Assert.True((await new ChangeStateProductCommandHandler(uow, new TestLocalizer()).Handle(new ChangeStateProductCommand { Id = KnownProducts.Transport }, CancellationToken.None)).Succeeded);

            var plan = await new CreatePlanCommandHandler(uow, new TestLocalizer()).Handle(new CreatePlanCommand
            {
                PlanRequestDto = new PlanRequestDto { ProductId = KnownProducts.Transport, Code = "T-2", Name = "T2", MonthlyPrice = 10m }
            }, CancellationToken.None);
            Assert.False(plan.Succeeded);

            var sub = await new CreateSubscriptionCommandHandler(uow, new TestClock(new DateOnly(2026, 11, 1)), new TestLocalizer()).Handle(new CreateSubscriptionCommand
            {
                CreateSubscriptionRequestDto = new CreateSubscriptionRequestDto { CustomerId = 1, PlanId = 1 }
            }, CancellationToken.None);
            Assert.False(sub.Succeeded);
            Assert.Contains(CreateSubscriptionCommandHandler.ProductInactiveMessage, sub.Messages);
        }

        [Fact]
        public async Task The_flags_of_the_product_decide_what_its_plans_carry()
        {
            // Producto sin límites base, sin IA y sin API: sus planes solo llevan precio.
            var dto = Hotel("simple");
            dto.HasCoreLimits = false;
            var id = await CreateAsync(dto);

            await using var db = _database.CreateContext(_user);
            var uow = HandlerKit.UnitOfWork(db, _user);
            var withLimits = await new CreatePlanCommandHandler(uow, new TestLocalizer()).Handle(new CreatePlanCommand
            {
                PlanRequestDto = new PlanRequestDto { ProductId = id, Code = "S-1", Name = "S", MonthlyPrice = 1m, MaxUsers = 3 }
            }, CancellationToken.None);
            Assert.False(withLimits.Succeeded);

            var withApi = await new CreatePlanCommandHandler(uow, new TestLocalizer()).Handle(new CreatePlanCommand
            {
                PlanRequestDto = new PlanRequestDto { ProductId = id, Code = "S-2", Name = "S", MonthlyPrice = 1m, ApiPlanSlug = "pro" }
            }, CancellationToken.None);
            Assert.False(withApi.Succeeded);

            var ok = await new CreatePlanCommandHandler(uow, new TestLocalizer()).Handle(new CreatePlanCommand
            {
                PlanRequestDto = new PlanRequestDto { ProductId = id, Code = "S-3", Name = "S", MonthlyPrice = 1m }
            }, CancellationToken.None);
            Assert.True(ok.Succeeded, string.Join(" ", ok.Messages));
        }

        [Fact]
        public void The_form_rejects_bad_codes_icons_and_missing_names()
        {
            var validator = new ProductRequestValidator();
            Assert.True(validator.Validate(Hotel()).IsValid);

            var bad = Hotel("hotel pro");
            bad.Icon = "<script>";
            bad.Name = "";
            var errors = validator.Validate(bad).Errors.Select(e => e.PropertyName).ToList();
            Assert.Contains(nameof(ProductRequestDto.Code), errors);
            Assert.Contains(nameof(ProductRequestDto.Icon), errors);
            Assert.Contains(nameof(ProductRequestDto.Name), errors);
        }
    }
}
