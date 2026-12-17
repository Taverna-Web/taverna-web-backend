using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarTabelasFichaOrdem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Fichas",
                columns: table => new
                {
                    IdFicha = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    NomePersonagem = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Vida = table.Column<int>(type: "int", nullable: false),
                    MaximoVida = table.Column<int>(type: "int", nullable: false),
                    Energia = table.Column<int>(type: "int", nullable: false),
                    MaximoEnergia = table.Column<int>(type: "int", nullable: false),
                    Nivel = table.Column<int>(type: "int", nullable: false),
                    Experiencia = table.Column<int>(type: "int", nullable: true),
                    CriadoEm = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETUTCDATE()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fichas", x => x.IdFicha);
                    table.ForeignKey(
                        name: "FK_Fichas_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AtributosOrdem",
                columns: table => new
                {
                    IdFicha = table.Column<int>(type: "int", nullable: false),
                    Agilidade = table.Column<int>(type: "int", nullable: false),
                    Forca = table.Column<int>(type: "int", nullable: false),
                    Vigor = table.Column<int>(type: "int", nullable: false),
                    Inteligencia = table.Column<int>(type: "int", nullable: false),
                    Presenca = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AtributosOrdem", x => x.IdFicha);
                    table.ForeignKey(
                        name: "FK_AtributosOrdem_Fichas_IdFicha",
                        column: x => x.IdFicha,
                        principalTable: "Fichas",
                        principalColumn: "IdFicha",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "CargosOrdem",
                columns: table => new
                {
                    IdFicha = table.Column<int>(type: "int", nullable: false),
                    Classe = table.Column<int>(type: "int", nullable: false),
                    SubClasse = table.Column<int>(type: "int", nullable: false),
                    Origem = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargosOrdem", x => x.IdFicha);
                    table.ForeignKey(
                        name: "FK_CargosOrdem_Fichas_IdFicha",
                        column: x => x.IdFicha,
                        principalTable: "Fichas",
                        principalColumn: "IdFicha",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PericiasOrdem",
                columns: table => new
                {
                    IdFicha = table.Column<int>(type: "int", nullable: false),
                    Pericia = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Bonus = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PericiasOrdem", x => new { x.IdFicha, x.Pericia });
                    table.CheckConstraint("CK_PericiasOrdem_Valor", "[Valor] IN (0, 5, 10, 15)");
                    table.ForeignKey(
                        name: "FK_PericiasOrdem_Fichas_IdFicha",
                        column: x => x.IdFicha,
                        principalTable: "Fichas",
                        principalColumn: "IdFicha",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Poderes",
                columns: table => new
                {
                    IdPoder = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFicha = table.Column<int>(type: "int", nullable: false),
                    Nome = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Magia = table.Column<bool>(type: "bit", nullable: false),
                    NivelPoder = table.Column<int>(type: "int", nullable: true),
                    CustoEnergia = table.Column<int>(type: "int", nullable: true),
                    Descricao = table.Column<string>(
                        type: "nvarchar(1000)",
                        maxLength: 1000,
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Poderes", x => x.IdPoder);
                    table.ForeignKey(
                        name: "FK_Poderes_Fichas_IdFicha",
                        column: x => x.IdFicha,
                        principalTable: "Fichas",
                        principalColumn: "IdFicha",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SanidadeOrdem",
                columns: table => new
                {
                    IdFicha = table.Column<int>(type: "int", nullable: false),
                    Sanidade = table.Column<int>(type: "int", nullable: false),
                    MaximoSanidade = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanidadeOrdem", x => x.IdFicha);
                    table.ForeignKey(
                        name: "FK_SanidadeOrdem_Fichas_IdFicha",
                        column: x => x.IdFicha,
                        principalTable: "Fichas",
                        principalColumn: "IdFicha",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ElementosOrdem",
                columns: table => new
                {
                    IdPoder = table.Column<int>(type: "int", nullable: false),
                    Elemento = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElementosOrdem", x => x.IdPoder);
                    table.ForeignKey(
                        name: "FK_ElementosOrdem_Poderes_IdPoder",
                        column: x => x.IdPoder,
                        principalTable: "Poderes",
                        principalColumn: "IdPoder",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Fichas_IdUsuario",
                table: "Fichas",
                column: "IdUsuario"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Poderes_IdFicha",
                table: "Poderes",
                column: "IdFicha"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AtributosOrdem");

            migrationBuilder.DropTable(name: "CargosOrdem");

            migrationBuilder.DropTable(name: "ElementosOrdem");

            migrationBuilder.DropTable(name: "PericiasOrdem");

            migrationBuilder.DropTable(name: "SanidadeOrdem");

            migrationBuilder.DropTable(name: "Poderes");

            migrationBuilder.DropTable(name: "Fichas");
        }
    }
}
