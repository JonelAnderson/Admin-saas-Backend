using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DS.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ProductsCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Product",
                schema: "Billing",
                table: "Subscriptions",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_Subscriptions_CustomerId_Product",
                schema: "Billing",
                table: "Subscriptions",
                newName: "IX_Subscriptions_CustomerId_ProductId");

            migrationBuilder.RenameColumn(
                name: "Product",
                schema: "Billing",
                table: "Plans",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_Plans_Product_Code",
                schema: "Billing",
                table: "Plans",
                newName: "IX_Plans_ProductId_Code");

            migrationBuilder.CreateTable(
                name: "Products",
                schema: "Billing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Icon = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    HasCoreLimits = table.Column<bool>(type: "boolean", nullable: false),
                    CompaniesLabel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    UsersLabel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    BranchesLabel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AllowsAi = table.Column<bool>(type: "boolean", nullable: false),
                    ApiMode = table.Column<int>(type: "integer", nullable: false),
                    ManagesInstances = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedBy = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            // Los productos que ya existían como enum (Plans.ProductId / Subscriptions.ProductId guardan 1 = ERP, 2 = API SUNAT, 3 = Académico,
            // 4 = Transporte): se siembran con esos mismos Id, así los planes y suscripciones actuales quedan enlazados sin tocar sus filas.
            // ApiMode: 0 = sin API, 1 = incluida (opcional), 2 = el propio producto. Orden de las categorías: ERP, Académico, Transporte, API SUNAT.
            migrationBuilder.Sql("""
                INSERT INTO "Billing"."Products"
                    ("Id","Code","Name","Description","Icon","SortOrder","HasCoreLimits","CompaniesLabel","UsersLabel","BranchesLabel",
                     "AllowsAi","ApiMode","ManagesInstances","IsActive","IsDeleted","CreatedBy","CreatedOn")
                OVERRIDING SYSTEM VALUE VALUES
                    (1,'erp','ERP','Sistema de gestión empresarial','icon-briefcase',1,true,'Empresas','Usuarios','Sucursales',true,1,true,true,false,'System',NOW()),
                    (3,'academic','Académico','Plataforma académica','icon-book-open',2,true,'Instituciones','Usuarios','Sedes',false,1,false,true,false,'System',NOW()),
                    (4,'transport','Transporte','Plataforma de transporte','icon-truck',3,true,'Empresas','Usuarios','Agencias',false,1,false,true,false,'System',NOW()),
                    (2,'api-sunat','API SUNAT','Emisión de comprobantes electrónicos por API','icon-cloud',4,false,'Empresas','Usuarios','Sucursales',false,2,false,true,false,'System',NOW());
                -- Los Id siguientes (productos nuevos desde la consola) siguen después del mayor sembrado (4). Sin SELECT: el script
                -- idempotente envuelve este SQL en un bloque DO, donde un SELECT sin destino falla.
                ALTER TABLE "Billing"."Products" ALTER COLUMN "Id" RESTART WITH 5;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_ProductId",
                schema: "Billing",
                table: "Subscriptions",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Code",
                schema: "Billing",
                table: "Products",
                column: "Code",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Products_ProductId",
                schema: "Billing",
                table: "Plans",
                column: "ProductId",
                principalSchema: "Billing",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_Products_ProductId",
                schema: "Billing",
                table: "Subscriptions",
                column: "ProductId",
                principalSchema: "Billing",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Products_ProductId",
                schema: "Billing",
                table: "Plans");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_Products_ProductId",
                schema: "Billing",
                table: "Subscriptions");

            migrationBuilder.DropTable(
                name: "Products",
                schema: "Billing");

            migrationBuilder.DropIndex(
                name: "IX_Subscriptions_ProductId",
                schema: "Billing",
                table: "Subscriptions");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                schema: "Billing",
                table: "Subscriptions",
                newName: "Product");

            migrationBuilder.RenameIndex(
                name: "IX_Subscriptions_CustomerId_ProductId",
                schema: "Billing",
                table: "Subscriptions",
                newName: "IX_Subscriptions_CustomerId_Product");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                schema: "Billing",
                table: "Plans",
                newName: "Product");

            migrationBuilder.RenameIndex(
                name: "IX_Plans_ProductId_Code",
                schema: "Billing",
                table: "Plans",
                newName: "IX_Plans_Product_Code");
        }
    }
}
