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
}
