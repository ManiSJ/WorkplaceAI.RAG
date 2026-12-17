using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkplaceAI.RAG.Migrations
{
    /// <inheritdoc />
    public partial class ChunkIndexColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChunkIndex",
                table: "DocumentChunks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChunkIndex",
                table: "DocumentChunks");
        }
    }
}
