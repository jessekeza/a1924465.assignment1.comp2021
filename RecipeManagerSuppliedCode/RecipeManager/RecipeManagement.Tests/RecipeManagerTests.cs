using System.Collections.Generic;
using System.Reflection;
using RecipeManagement.Core;
using Xunit;

namespace RecipeManagement.Tests;

/// <summary>
/// Example tests from the assignment specification. Add your own tests as you work.
/// </summary>
public sealed class RecipeManagerTests
{
    [Fact]
    public void Constructor_BuildsRecipeDictionary()
    {
        var manager = CreateManager();
        Assert.Equal(2, manager.RecipeCount);
        Assert.Equal("Recipe A", manager.FindRecipe(10)?.Title);
    }

    [Fact]
    public void InstructionsAreCompletedInFileOrder()
    {
        var manager = CreateManager();
        Assert.True(manager.StartCooking(10));
        Assert.Equal("First step", manager.PeekNextInstruction());
        Assert.Equal("First step", manager.CompleteNextInstruction());
        Assert.Equal("Second step", manager.PeekNextInstruction());
    }

    [Fact]
    public void RemovedRecipesAreRestoredLastInFirstOut()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(10);
        manager.AddRecipeToCookingPlan(20);
        manager.RemoveRecipeFromCookingPlan(10);
        manager.RemoveRecipeFromCookingPlan(20);
        Assert.Equal(20, manager.PeekLastRemovedRecipe());
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.Equal(new[] { 20 }, manager.GetCookingPlan());
    }

    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Recipe A",
                Ingredients = new() { "1 apple" },
                Instructions = new() { "First step", "Second step" }
            },
            new Recipe
            {
                Id = 20,
                Title = "Recipe B"
            }
        });
    }

    // ---------------------- My Tests ----------------------
    [Fact]
    public void AddRecipe_WhenValid_ReturnsTrue()
    {
        var manager = CreateManager();
        var newRecipe = new Recipe { Id = 30, Title = "Recipe C" };

        bool result = manager.AddRecipe(newRecipe);

        Assert.True(result);
        Assert.Same(newRecipe, manager.FindRecipe(30));
        Assert.Equal(3, manager.RecipeCount);
    }

    [Fact]
    public void AddRecipe_Null_ThrowsArgumentNullException()
    {
        var manager = CreateManager();

        Assert.Throws<ArgumentNullException>(() => manager.AddRecipe(null!)); // null! used to suppress null warning argument
    }

    [Fact]
    public void AddRecipe_DuplicateID_ReturnsFalse()
    {
        var manager = CreateManager();
        var duplicateRecipe = new Recipe { Id = 10, Title = "Different Recipe A" };

        bool result = manager.AddRecipe(duplicateRecipe);

        Assert.False(result);
        Assert.Equal("Recipe A", manager.FindRecipe(10)?.Title);
        Assert.Equal(2, manager.RecipeCount);
    }

    [Fact]
    public void FineRecipe_MisssingId_ReturnsNull()
    {
        var manager = CreateManager();

        Recipe? result = manager.FindRecipe(100);

        Assert.Null(result);
    }

    [Fact]
    public void AddIngredientsToShoppingList()
    {
        var manager = CreateManager();

        int added = manager.AddIngredientsToShoppingList(10);

        Assert.Equal(1, added);
        Assert.Equal(new[] { "1 apple" }, manager.GetShoppingList());
    }

    [Fact]
    public void ClearShoppingList_WorksProperly()
    {
        var manager = CreateManager();
        manager.AddIngredientsToShoppingList(10);

        manager.ClearShoppingList();

        Assert.Empty(manager.GetShoppingList());
        Assert.Equal(0, manager.ShoppingItemCount);
    }

    [Fact]
    public void AddRecipeToCookingPlan_Duplicate_ReturnsFalse()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(10);

        bool result = manager.AddRecipeToCookingPlan(10);

        Assert.False(result);
        Assert.Equal(1, manager.CookingPlanCount);

    }

    [Fact]
    public void RestoreLastRemovedRecipe_EmptyStack_ReturnsFalse()
    {
        var manager = CreateManager();

        bool result = manager.RestoreLastRemovedRecipe();

        Assert.False(result);
    }

    [Fact]
    public void CompleteNextInstruction_EmptyQueue_ReturnsNull()
    {
        var manager = CreateManager();

        string? result = manager.CompleteNextInstruction();

        Assert.Null(result);
    }

    [Fact]
    public void RemoveRecipe_IfInCookingPlan_ReturnsFalse()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(10);

        bool result = manager.RemoveRecipe(10);

        Assert.False(result);
        Assert.NotNull(manager.FindRecipe(10));
    }

    [Fact]
    public void StartCooking_WithNoInstructions_ReturnsFalse()
    {
        var manager = CreateManager();

        bool result = manager.StartCooking(20);

        Assert.False(result);
    }


    // < --------------- Part B Tests --------------- >

    [Fact]
    public void AddSavedRecipe_ExistingRecipe_ReturnsTrue()
    {
        var manager = CreateManager();

        bool result = manager.AddSavedRecipe(10);

        Assert.True(result);
        Assert.True(manager.IsRecipeSaved(10));
        Assert.Equal(new[] { 10 }, manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_MissingRecipe_ReturnsFalse()
    {
        var manager = CreateManager();

        bool result = manager.AddSavedRecipe(99);

        Assert.False(result);
        Assert.False(manager.IsRecipeSaved(99));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_NonPositiveId_ReturnsFalse()
    {
        var manager = CreateManager();

        Assert.False(manager.AddSavedRecipe(0));
        Assert.False(manager.AddSavedRecipe(-5));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_Duplicate_ReturnsFalseAndOnlyStoredOnce()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(10);

        bool result = manager.AddSavedRecipe(10);

        Assert.False(result);
        Assert.Equal(new[] { 10 }, manager.GetSavedRecipes());
    }

    [Fact]
    public void RemoveSavedRecipe_SavedRecipe_ReturnsTrueAndIsRemoved()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(10);

        bool result = manager.RemoveSavedRecipe(10);

        Assert.True(result);
        Assert.False(manager.IsRecipeSaved(10));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void RemoveSavedRecipe_NotAdded_ReturnsFalse()
    {
        var manager = CreateManager();

        bool result = manager.RemoveSavedRecipe(10);

        Assert.False(result);
    }

    [Fact]
    public void RemoveSavedRecipe_DoesNotAffectOtherRecipesSaved()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(10);
        manager.AddSavedRecipe(20);

        manager.RemoveSavedRecipe(10);

        Assert.True(manager.IsRecipeSaved(20));
        Assert.Equal(new[] { 20 }, manager.GetSavedRecipes());
    }

    [Fact]
    public void IsRecipeSaved_NothingSaved_ReturnsFalse()
    {
        var manager = CreateManager();

        Assert.False(manager.IsRecipeSaved(10));
    }

    [Fact]
    public void GetSavedRecipes_NothingSaved_ReturnsEmptyList()
    {
        var manager = CreateManager();

        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void GetSavedRecipes_AddedOutOfOrder_ReturnsAscendingOrder()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(20);
        manager.AddSavedRecipe(10);

        Assert.Equal(new[] { 10, 20 }, manager.GetSavedRecipes());
    }

    [Fact]
    public void SearchByTitle_DifferentCases_Matches()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Subway" });

        var result = manager.SearchByTitle("sUbWaY");

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void SearchByTitle_PartialText_ReturnsMatch()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Subway" });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Zambreros" });

        var result = manager.SearchByTitle("reros");

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public void SearchByTitle_MatchesMultipleRecipes_ReturnsEachOnce()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger" });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Cheese Burger" });
        manager.AddRecipe(new Recipe { Id = 3, Title = "Garden Salad" });

        var result = manager.SearchByTitle("burger");

        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.Id == 1);
        Assert.Contains(result, r => r.Id == 2);
    }

    [Fact]
    public void SearchByTitle_NoMatch_ReturnsEmptyList()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Whopper" });

        var result = manager.SearchByTitle("pizza");

        Assert.Empty(result);
    }
    [Fact]
    public void SearchByIngredient_DifferentCase_StillMatches()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "BBQ Burger", Ingredients = new() { "lettuce", "tomato" } });
        var result = manager.SearchByIngredient("lETTuCE");

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void SearchByIngredient_WordInMiddleOfIngredient_Matches()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Chicken Burger", Ingredients = new() { "10 chicken patty", "tomato" } });
        var result = manager.SearchByIngredient("patty");

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void SearchByIngredient_MultipleIngredientsMatch_OneRecipeReturns()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Chicken Stew", Ingredients = new() { "1 chicken breast", "2 cups chicken stock" } });

        var result = manager.SearchByIngredient("chicken");

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void SearchByIngredient_SharedIngredients_ReturnsEveryMatchingRecipe()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Chicken Sushi", Ingredients = new() { "chicken", "lite soy sauce" } });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Beef Sushi", Ingredients = new() { "beef", "soy sauce" } });
        manager.AddRecipe(new Recipe { Id = 3, Title = "Vegan Sushi", Ingredients = new() { "lettuce" } });

        var result = manager.SearchByIngredient("soy");

        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.Id == 1);
        Assert.Contains(result, r => r.Id == 2);
    }

    [Fact]
    public void SearchByIngredient_NoMatch_ReturnsEmptyList()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Chicken Burger", Ingredients = new() { "1 chicken breast" } });

        var result = manager.SearchByIngredient("kangaroo");

        Assert.Empty(result);
    }

    [Fact]
    public void GetHighestProteinRecipes_ReturnsDescendingOrder()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger", Nutrition = new NutritionInfo { ProteinG = 30 } });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Chicken Sushi", Nutrition = new NutritionInfo { ProteinG = 45 } });
        manager.AddRecipe(new Recipe { Id = 3, Title = "Vegan Sushi", Nutrition = new NutritionInfo { ProteinG = 3 } });

        var result = manager.GetHighestProteinRecipes(3);

        Assert.Equal(3, result.Count);
        Assert.Equal(2, result[0].Id);
        Assert.Equal(1, result[1].Id);
        Assert.Equal(3, result[2].Id);
    }

    [Fact]
    public void GetHighestProteinRecipes_CountSmallerThanAvailable_ReturnsOnlyTop()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger", Nutrition = new NutritionInfo { ProteinG = 30 } });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Chicken Sushi", Nutrition = new NutritionInfo { ProteinG = 45 } });

        var result = manager.GetHighestProteinRecipes(1);

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public void GetHighestProteinRecipes_CountLargerThanAvailable_ReturnsAllMatching()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger", Nutrition = new NutritionInfo { ProteinG = 30 } });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Chicken Sushi", Nutrition = new NutritionInfo { ProteinG = 45 } });

        var result = manager.GetHighestProteinRecipes(100);

        Assert.Equal(2, result.Count);
        Assert.Equal(2, result[0].Id);
        Assert.Equal(1, result[1].Id);
    }

    [Fact]
    public void GetHighestProteinRecipes_NutritionIsNull_ExcludesRecipe()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger", Nutrition = new NutritionInfo { ProteinG = 30 } });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Garden Salad", Nutrition = null });

        var result = manager.GetHighestProteinRecipes(100);

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void GetHighestProteinRecipes_ProteinIsNull_ExcludesRecipe()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger", Nutrition = new NutritionInfo { ProteinG = 30 } });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Vegan Sushi", Nutrition = new NutritionInfo() });

        var result = manager.GetHighestProteinRecipes(100);

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void GetHighestProteinRecipes_NoProteinData_ReturnsEmptyList()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Garden Salad", Nutrition = null });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Vegan Sushi", Nutrition = new NutritionInfo() });

        var result = manager.GetHighestProteinRecipes(5);

        Assert.Empty(result);
    }

    [Fact]
    public void GetHighestProteinRecipes_ZeroCount_ReturnsEmptyList()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger", Nutrition = new NutritionInfo { ProteinG = 30 } });

        var result = manager.GetHighestProteinRecipes(0);

        Assert.Empty(result);
    }

    [Fact]
    public void GetHighestProteinRecipes_NegativeCount_ReturnsEmptyList()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Burger", Nutrition = new NutritionInfo { ProteinG = 30 } });

        var result = manager.GetHighestProteinRecipes(-3);

        Assert.Empty(result);
    }

    [Fact]
    public void GetSavedRecipes_MultipleSaved_ReturnsAllSavedIds()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(10);
        manager.AddSavedRecipe(20);

        var result = manager.GetSavedRecipes();

        Assert.Equal(2, result.Count);
        Assert.Contains(10, result);
        Assert.Contains(20, result);
    }

    [Fact]
    public void PartB_Workflow_SearchReportAndSavedRecipesWorkWithPartA()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 1, Title = "Beef Sushi", Ingredients = new() { "beef", "soy sauce" }, Nutrition = new NutritionInfo { ProteinG = 30 } });
        manager.AddRecipe(new Recipe { Id = 2, Title = "Chicken Sushi", Ingredients = new() { "chicken", "lite soy sauce" }, Nutrition = new NutritionInfo { ProteinG = 45 } });

        var searchResult = manager.SearchByIngredient("soy");
        int topProteinId = manager.GetHighestProteinRecipes(1)[0].Id;

        Assert.Equal(2, searchResult.Count);
        Assert.Equal(2, topProteinId);

        Assert.True(manager.AddSavedRecipe(topProteinId));
        Assert.True(manager.IsRecipeSaved(topProteinId));

        Assert.True(manager.AddRecipeToCookingPlan(topProteinId));
        Assert.False(manager.RemoveRecipe(topProteinId));

        Assert.True(manager.RemoveSavedRecipe(topProteinId));
        Assert.False(manager.IsRecipeSaved(topProteinId));
    }
}
