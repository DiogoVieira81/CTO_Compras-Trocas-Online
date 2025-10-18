using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class IntegrityAndBussinessRestrictions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_Users_RatedId",
                table: "UserRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings");

            migrationBuilder.AlterColumn<string>(
                name: "ProfileImage",
                table: "Users",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Users",
                type: "nvarchar(14)",
                maxLength: 14,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "Users",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AvgRating",
                table: "Users",
                type: "decimal(3,2)",
                precision: 3,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)");

            migrationBuilder.AlterColumn<string>(
                name: "ImageURL",
                table: "UserRatings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "UserRatings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Reports",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ImageURL",
                table: "ImageAds",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Ads",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "SendingCost",
                table: "Ads",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Ads",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Ads",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AvgRating",
                table: "Ads",
                type: "decimal(3,2)",
                precision: 3,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)");

            migrationBuilder.AlterColumn<string>(
                name: "ImageURL",
                table: "AdRatings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "AdRatings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Phone",
                table: "Users",
                column: "Phone",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_User_Avg_Rating_Value1",
                table: "Users",
                sql: "[AvgRating] >= 1 AND [AvgRating] <= 5");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Rating_Value_Range",
                table: "UserRatings",
                sql: "[Rating] BETWEEN 1 AND 5");

            migrationBuilder.AddCheckConstraint(
                name: "RI_Rated_Id_Higher_That_0",
                table: "UserRatings",
                sql: "[RatedId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_Rater_Id_Higher_That_0",
                table: "UserRatings",
                sql: "[RaterId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_(Transaction)_State_Allowed_Values",
                table: "Transactions",
                sql: "[State] IN ('Pendente', 'Enviado para o armazém', 'Recebido')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Paymment Method_Allowed_Values",
                table: "Transactions",
                sql: "[PaymentMethod] IN ('MBWay', 'Cartão Bancário')");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Transaction)_Ad_Id_Higher_That_0",
                table: "Transactions",
                sql: "[AdId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Transaction)_Quantity_Higher_That_0",
                table: "Transactions",
                sql: "[Quantity] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Transaction)_Value_Higher_That_0",
                table: "Transactions",
                sql: "[Value] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_Buyer_Id_Higher_That_0",
                table: "Transactions",
                sql: "[BuyerId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reason_Allowed_Values",
                table: "Reports",
                sql: "[Reason] IN ('Dados de vendedor errados', 'Problemas com o artigo/serviço', 'Anúncio enganoso (não fraudulento)', 'Fraude', 'Conteúdo ofensivo ou de mau gosto')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_State_Allowed_Values1",
                table: "Reports",
                sql: "[State] IN ('Aprovada', 'Negada', 'Em análise')");

            migrationBuilder.AddCheckConstraint(
                name: "RI_Ad_Id_Higher_That_0",
                table: "Reports",
                sql: "[AdId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_Author_Id_Higher_That_0",
                table: "Reports",
                sql: "[AuthorId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Image)_Ad_Id_Higher_That_0",
                table: "ImageAds",
                sql: "[AdId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Favourite)_Ad_Id_Higher_That_0",
                table: "Favorites",
                sql: "[AdId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Favourite)_User_Id_Higher_That_0",
                table: "Favorites",
                sql: "[UserId] > 0");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Price_Higher_That_0_Or_Null",
                table: "Ads",
                sql: "[Price] > 0 OR [Price] IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quantity_Allowed_Value",
                table: "Ads",
                sql: "[Quantity] BETWEEN 1 AND 1000");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sending_Cost_Value",
                table: "Ads",
                sql: "[SendingCost] >= 0 OR [SendingCost] IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_State_Allowed_Values",
                table: "Ads",
                sql: "[State] IN ('Novo', 'Em bom estado', 'Usado')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_User_Avg_Rating_Value",
                table: "Ads",
                sql: "[AvgRating] >= 1 AND [AvgRating] <= 5");

            migrationBuilder.AddCheckConstraint(
                name: "RI_Category_Id_Higher_That_0",
                table: "Ads",
                sql: "[CategoryId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_Seller_Id_Higher_That_0",
                table: "Ads",
                sql: "[SellerId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_(Ad)_Rating_Value_Range",
                table: "AdRatings",
                sql: "[Rating] BETWEEN 1 AND 5");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Ad)_Ad_Id_Higher_That_0",
                table: "AdRatings",
                sql: "[AdId] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "RI_(Ad)_Rater_Id_Higher_That_0",
                table: "AdRatings",
                sql: "[RaterId] > 0");

            migrationBuilder.AddForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions",
                column: "BuyerId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_Users_RatedId",
                table: "UserRatings",
                column: "RatedId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_Users_RatedId",
                table: "UserRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Phone",
                table: "Users");

            migrationBuilder.DropCheckConstraint(
                name: "CK_User_Avg_Rating_Value1",
                table: "Users");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Rating_Value_Range",
                table: "UserRatings");

            migrationBuilder.DropCheckConstraint(
                name: "RI_Rated_Id_Higher_That_0",
                table: "UserRatings");

            migrationBuilder.DropCheckConstraint(
                name: "RI_Rater_Id_Higher_That_0",
                table: "UserRatings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_(Transaction)_State_Allowed_Values",
                table: "Transactions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Paymment Method_Allowed_Values",
                table: "Transactions");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Transaction)_Ad_Id_Higher_That_0",
                table: "Transactions");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Transaction)_Quantity_Higher_That_0",
                table: "Transactions");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Transaction)_Value_Higher_That_0",
                table: "Transactions");

            migrationBuilder.DropCheckConstraint(
                name: "RI_Buyer_Id_Higher_That_0",
                table: "Transactions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Reason_Allowed_Values",
                table: "Reports");

            migrationBuilder.DropCheckConstraint(
                name: "CK_State_Allowed_Values1",
                table: "Reports");

            migrationBuilder.DropCheckConstraint(
                name: "RI_Ad_Id_Higher_That_0",
                table: "Reports");

            migrationBuilder.DropCheckConstraint(
                name: "RI_Author_Id_Higher_That_0",
                table: "Reports");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Image)_Ad_Id_Higher_That_0",
                table: "ImageAds");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Favourite)_Ad_Id_Higher_That_0",
                table: "Favorites");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Favourite)_User_Id_Higher_That_0",
                table: "Favorites");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Name",
                table: "Categories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Price_Higher_That_0_Or_Null",
                table: "Ads");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quantity_Allowed_Value",
                table: "Ads");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sending_Cost_Value",
                table: "Ads");

            migrationBuilder.DropCheckConstraint(
                name: "CK_State_Allowed_Values",
                table: "Ads");

            migrationBuilder.DropCheckConstraint(
                name: "CK_User_Avg_Rating_Value",
                table: "Ads");

            migrationBuilder.DropCheckConstraint(
                name: "RI_Category_Id_Higher_That_0",
                table: "Ads");

            migrationBuilder.DropCheckConstraint(
                name: "RI_Seller_Id_Higher_That_0",
                table: "Ads");

            migrationBuilder.DropCheckConstraint(
                name: "CK_(Ad)_Rating_Value_Range",
                table: "AdRatings");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Ad)_Ad_Id_Higher_That_0",
                table: "AdRatings");

            migrationBuilder.DropCheckConstraint(
                name: "RI_(Ad)_Rater_Id_Higher_That_0",
                table: "AdRatings");

            migrationBuilder.AlterColumn<string>(
                name: "ProfileImage",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(14)",
                oldMaxLength: 14);

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<decimal>(
                name: "AvgRating",
                table: "Users",
                type: "decimal(3,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)",
                oldPrecision: 3,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageURL",
                table: "UserRatings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "UserRatings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Reports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageURL",
                table: "ImageAds",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Ads",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<decimal>(
                name: "SendingCost",
                table: "Ads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Ads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Ads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AvgRating",
                table: "Ads",
                type: "decimal(3,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)",
                oldPrecision: 3,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageURL",
                table: "AdRatings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "AdRatings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions",
                column: "BuyerId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_Users_RatedId",
                table: "UserRatings",
                column: "RatedId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
