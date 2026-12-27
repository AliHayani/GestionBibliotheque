using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionBibliotheque.Migrations;

/// <inheritdoc />
public partial class _20261226220351_AjoutEmprunts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Etudiants",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Prenom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Etudiants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Exemplaires",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                LivreId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Exemplaires", x => x.Id);
                table.ForeignKey(
                    name: "FK_Exemplaires_Livres_LivreId",
                    column: x => x.LivreId,
                    principalTable: "Livres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Emprunts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EtudiantId = table.Column<int>(type: "int", nullable: false),
                ExemplaireId = table.Column<int>(type: "int", nullable: false),
                DateEmprunt = table.Column<DateTime>(type: "datetime2", nullable: false),
                DateLimite = table.Column<DateTime>(type: "datetime2", nullable: false),
                DateRetour = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Emprunts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Emprunts_Etudiants_EtudiantId",
                    column: x => x.EtudiantId,
                    principalTable: "Etudiants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Emprunts_Exemplaires_ExemplaireId",
                    column: x => x.ExemplaireId,
                    principalTable: "Exemplaires",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Emprunts_EtudiantId",
            table: "Emprunts",
            column: "EtudiantId");

        migrationBuilder.CreateIndex(
            name: "IX_Emprunts_ExemplaireId",
            table: "Emprunts",
            column: "ExemplaireId",
            unique: true,
            filter: "[DateRetour] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Etudiants_Email",
            table: "Etudiants",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Exemplaires_Code",
            table: "Exemplaires",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Exemplaires_LivreId",
            table: "Exemplaires",
            column: "LivreId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Emprunts");

        migrationBuilder.DropTable(
            name: "Etudiants");

        migrationBuilder.DropTable(
            name: "Exemplaires");
    }
}
