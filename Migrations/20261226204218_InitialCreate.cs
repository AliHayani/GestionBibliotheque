using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionBibliotheque.Migrations;

/// <inheritdoc />
public partial class _20261226204218_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Livres",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Titre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Auteur = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Isbn = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Categorie = table.Column<int>(type: "int", nullable: false),
                Annee = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Livres", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Livres_Isbn",
            table: "Livres",
            column: "Isbn",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Livres");
    }
}
