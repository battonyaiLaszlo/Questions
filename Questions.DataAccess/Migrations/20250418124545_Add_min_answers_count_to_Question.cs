using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Questions.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Add_min_answers_count_to_Question : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MinAnswers",
                table: "Questions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinAnswers",
                table: "Questions");
        }
    }
}
