using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using Microsoft.Win32.SafeHandles;

namespace RecipeManagement.Core;

/// <summary>
/// Implement this class using the five Part A collections as private fields:
/// Dictionary&lt;int, Recipe&gt;, List&lt;string&gt;, LinkedList&lt;int&gt;,
/// Stack&lt;int&gt; and Queue&lt;string&gt;. Part B adds a SortedSet&lt;int&gt; of saved recipe IDs plus LINQ
/// </summary>
public sealed class RecipeManager : IRecipeManager
{
    private readonly Dictionary<int, Recipe> _recipes = new();
    private readonly List<string> _shoppingList = new();
    private readonly LinkedList<int> _cookingPlan = new();
    private readonly Stack<int> _removedRecipes = new();
    private readonly Queue<string> _pendingInstructions = new();
    private readonly SortedSet<int> _savedRecipes = new();

    public RecipeManager(IEnumerable<Recipe> recipes)
    {
        ArgumentNullException.ThrowIfNull(recipes);

        foreach (Recipe recipe in recipes)
        {
            ValidateOrThrow(recipe, nameof(recipes));

            if (_recipes.ContainsKey(recipe.Id))
            {
                throw new ArgumentException($"Duplicate recipe ID already present: {recipe.Id}.", nameof(recipes));
            }
            else
            {
                _recipes.Add(recipe.Id, recipe);
            }
        }
    }

    public int RecipeCount => _recipes.Count;
    public int ShoppingItemCount => _shoppingList.Count;
    public int CookingPlanCount => _cookingPlan.Count;
    public int PendingInstructionCount => _pendingInstructions.Count;
    public int RemovedRecipeCount => _removedRecipes.Count;

    /// <summary>
    /// Shared validity check for each recipe, which covers: non-null, positive ID
    /// non-blank title. To be used by constructor and below methods.
    /// </summary>

    private static bool IsValid(Recipe recipe) =>
        recipe.Id > 0 && !string.IsNullOrWhiteSpace(recipe.Title);
    private static void ValidateOrThrow(Recipe recipe, string paramName)
    {
        ArgumentNullException.ThrowIfNull(recipe, paramName);

        if (IsValid(recipe))
        {
            return;
        }

        if (recipe.Id <= 0)
        {
            throw new ArgumentException($"Recipe ID must be positive integer. Received: {recipe.Id}", paramName);
        }

        if (string.IsNullOrWhiteSpace(recipe.Title))
        {
            throw new ArgumentException("Recipe title cannot be empty.", paramName);

        }
    }

    // ---------- Recipe Methods Catalogue ----------

    public bool AddRecipe(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        if (!IsValid(recipe))
        {
            return false;
        }

        return _recipes.TryAdd(recipe.Id, recipe);
    }

    public Recipe? FindRecipe(int recipeId)
    {
        if (_recipes.TryGetValue(recipeId, out Recipe? recipe))
        {
            return recipe;
        }
        else
        {
            return null;
        }
    }


    public bool RemoveRecipe(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId) || _cookingPlan.Contains(recipeId))
        {
            return false;
        }

        return _recipes.Remove(recipeId);
    }


    // ---------- Shopping List Methods Catalogue ----------
    public int AddIngredientsToShoppingList(int recipeId)
    {
        Recipe? recipe = FindRecipe(recipeId);
        if (recipe is null)
        {
            return 0;
        }
        _shoppingList.AddRange(recipe.Ingredients);
        return recipe.Ingredients.Count;
    }

    public IReadOnlyList<string> GetShoppingList()
    {
        return _shoppingList.AsReadOnly();
    }
    public void ClearShoppingList()
    {
        _shoppingList.Clear();
    }

    // ---------- Cooking Plan Methods Catalogue ----------
    public bool AddRecipeToCookingPlan(int recipeId)
    {
        if (FindRecipe(recipeId) is null || _cookingPlan.Contains(recipeId))
        {
            return false;
        }

        _cookingPlan.AddLast(recipeId);
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        LinkedListNode<int>? node = _cookingPlan.Find(recipeId);
        if (node is null)
        {
            return false;
        }

        _cookingPlan.Remove(node);
        _removedRecipes.Push(recipeId);
        return true;

    }

    public bool RestoreLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0)
        {
            return false;
        }

        int recipeId = _removedRecipes.Pop();
        if (FindRecipe(recipeId) is null || _cookingPlan.Contains(recipeId))
        {
            return false;
        }

        _cookingPlan.AddLast(recipeId);
        return true;
    }

    public int? PeekLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0)
        {
            return null;
        }

        return _removedRecipes.Peek();
    }

    public IReadOnlyList<int> GetCookingPlan()
    {
        return _cookingPlan.ToList().AsReadOnly();
    }


    // ---------- Cooking Methods Catalogue ---------- 
    public bool StartCooking(int recipeId)
    {
        Recipe? recipe = FindRecipe(recipeId);

        if (recipe is null || recipe.Instructions.Count == 0)
        {
            return false;
        }

        _pendingInstructions.Clear();
        foreach (string instruction in recipe.Instructions)
        {
            _pendingInstructions.Enqueue(instruction);
        }

        return true;
    }

    public string? PeekNextInstruction()
    {
        if (_pendingInstructions.Count == 0)
        {
            return null;
        }
        return _pendingInstructions.Peek();
    }

    public string? CompleteNextInstruction()

    {
        if (_pendingInstructions.Count == 0)
        {
            return null;
        }
        return _pendingInstructions.Dequeue();
    }


    // ---------- Part B Implementation ----------
    public IReadOnlyList<Recipe> SearchByTitle(string searchText)
    {
        ArgumentNullException.ThrowIfNull(searchText);

        return _recipes.Values
            .Where(recipe => recipe.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase)) //keep titles containing the text, ignoring case
            .ToList().AsReadOnly();
    }

    public IReadOnlyList<Recipe> SearchByIngredient(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return _recipes.Values.ToList().AsReadOnly();
        }

        return _recipes.Values.Where(recipe => recipe.Ingredients.Any(ingredient => //keep a recipe if ANY ingredient line contains the text, case-insensitive
        ingredient.Contains(searchText, StringComparison.OrdinalIgnoreCase)))
        .ToList().AsReadOnly();
    }
    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<Recipe>(); //zero or negative count return an empty array
        }

        return _recipes.Values.Where(recipe => recipe.Nutrition?.ProteinG != null) //drops recipes with no nutrition or proteinG; nutrition can be null
        .OrderByDescending(recipe => recipe.Nutrition?.ProteinG) //orders by largest protein first
        .Take(count) //take as many as count, fewer is fine
        .ToList().AsReadOnly();
    }

    public bool AddSavedRecipe(int recipeId)
    {
        if (FindRecipe(recipeId) is null)
        {
            return false;
        }

        return _savedRecipes.Add(recipeId);
    }
    public bool RemoveSavedRecipe(int recipeId)
    {
        return _savedRecipes.Remove(recipeId);
    }

    public bool IsRecipeSaved(int recipeId)
    {
        return _savedRecipes.Contains(recipeId);
    }

    public IReadOnlyList<int> GetSavedRecipes()
    {
        return _savedRecipes.ToList().AsReadOnly();
    }
}