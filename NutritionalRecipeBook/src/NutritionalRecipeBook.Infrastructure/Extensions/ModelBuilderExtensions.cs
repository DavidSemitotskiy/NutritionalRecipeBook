using Microsoft.EntityFrameworkCore;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Infrastructure.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.SeedUsers();
            modelBuilder.SeedRecipes();
            modelBuilder.SeedRatings();
        }

        private static void SeedUsers(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Email = "davidsemitotskiy@gmail.com",
                    FirstName = "Davyd",
                    EmailConfirmed = true,
                    LastLogin = DateTime.UtcNow,
                    LastName = "Semytotskyi",
                    NormalizedEmail = "DAVIDSEMITOTSKIY@GMAIL.COM",
                    NormalizedUserName = "SIMIK",
                    PasswordHash = "AQAAAAIAAYagAAAAEOu8GM4TrhphEuhPZrP2gqkKGfhxbmZXNqMo7z51Su2jVl8UuWeOQ98xL6DOlwrr+A==",
                    RegistrationDate = DateTime.UtcNow,
                    UserName = "Simik",
                    SecurityStamp = "OV7I3QXFAPY2XKR3CSWINUN42HTX42V5"
                });
        }

        private static void SeedRecipes(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recipe>().HasData(
                new Recipe
                {
                    Id = 1,
                    UserId = 1,
                    Category = "Dessert",
                    PhotoFileName = "bananaCake_e20854c4-4a7b-43fe-b864-e6df23ccb815.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Banana cake",
                    Description = "Description...",
                    ServingSize = 2,
                    TotalCookingTime = 45,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 2,
                    UserId = 1,
                    Category = "Breakfast",
                    PhotoFileName = "omelette_1d873caf-45d0-45b2-b13b-f0de98b0c74d.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Omelette",
                    Description = "Description...",
                    ServingSize = 1,
                    TotalCookingTime = 20,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 3,
                    UserId = 1,
                    Category = "Lunch",
                    PhotoFileName = "salad_31a57c37-1fd0-4c4f-bd3b-4b4bb4bba68d.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Salad",
                    Description = "Description...",
                    ServingSize = 2,
                    TotalCookingTime = 15,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 4,
                    UserId = 1,
                    Category = "Lunch",
                    PhotoFileName = "soup_471bf18e-cde8-42ba-8d45-84624ea6d811.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Soup",
                    Description = "Description...",
                    ServingSize = 2,
                    TotalCookingTime = 100,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 5,
                    UserId = 1,
                    Category = "Dinner",
                    PhotoFileName = "pasta_d534f96f-b93f-4bf6-8c6a-7a5ea05d797b.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Pasta",
                    Description = "Description...",
                    ServingSize = 2,
                    TotalCookingTime = 34,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 6,
                    UserId = 1,
                    Category = "Dinner",
                    PhotoFileName = "roastedMeat_7843e438-d361-4590-96ee-36f0bdb10446.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Roasted meat",
                    Description = "Description...",
                    ServingSize = 2,
                    TotalCookingTime = 120,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 7,
                    UserId = 1,
                    Category = "Dessert",
                    PhotoFileName = "cookies_df3aa781-9969-4205-b24d-17d72f58734b.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Cookies",
                    Description = "Description...",
                    ServingSize = 5,
                    TotalCookingTime = 120,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 8,
                    UserId = 1,
                    Category = "Dessert",
                    PhotoFileName = "pie_50d8eb58-f404-4e1d-89f6-2564e7697bdd.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Pie",
                    Description = "Description...",
                    ServingSize = 2,
                    TotalCookingTime = 60,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 9,
                    UserId = 1,
                    Category = "Snack",
                    PhotoFileName = null,
                    Preparation = "Preparation steps....",
                    RecipeName = "Granola bar",
                    Description = "Description...",
                    ServingSize = 1,
                    TotalCookingTime = 15,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 10,
                    UserId = 1,
                    Category = "Dessert",
                    PhotoFileName = "iceCream_adce0786-96be-4680-9fa7-05c2aac2e5d9.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Ice cream",
                    Description = "Description...",
                    ServingSize = 1,
                    TotalCookingTime = 40,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                },
                new Recipe
                {
                    Id = 11,
                    UserId = 1,
                    Category = "Snack",
                    PhotoFileName = "fruitCup_67e72332-1057-4d29-984d-c6013460d4c7.jpg",
                    Preparation = "Preparation steps....",
                    RecipeName = "Fruit cup",
                    Description = "Description...",
                    ServingSize = 1,
                    TotalCookingTime = 20,
                    VideoTutorialName = null,
                    VideoTutorialFileName = null
                });
        }

        private static void SeedRatings(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rating>().HasData(
                new Rating
                {
                    Id = 1,
                    UserId = 1,
                    RecipeId = 1,
                    Score = 4
                },
                new Rating
                {
                    Id = 2,
                    UserId = 1,
                    RecipeId = 2,
                    Score = 2
                },
                new Rating
                {
                    Id = 3,
                    UserId = 1,
                    RecipeId = 3,
                    Score = 4
                },
                new Rating
                {
                    Id = 4,
                    UserId = 1,
                    RecipeId = 4,
                    Score = 4
                },
                new Rating
                {
                    Id = 5,
                    UserId = 1,
                    RecipeId = 5,
                    Score = 5
                },
                new Rating
                {
                    Id = 6,
                    UserId = 1,
                    RecipeId = 6,
                    Score = 1
                },
                new Rating
                {
                    Id = 7,
                    UserId = 1,
                    RecipeId = 7,
                    Score = 4
                },
                new Rating
                {
                    Id = 8,
                    UserId = 1,
                    RecipeId = 8,
                    Score = 2
                },
                new Rating
                {
                    Id = 9,
                    UserId = 1,
                    RecipeId = 9,
                    Score = 4
                },
                new Rating
                {
                    Id = 10,
                    UserId = 1,
                    RecipeId = 10,
                    Score = 4
                },
                new Rating
                {
                    Id = 11,
                    UserId = 1,
                    RecipeId = 11,
                    Score = 3
                });
        }
    }
}