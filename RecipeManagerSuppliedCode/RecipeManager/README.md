# Recipe Management System

A console recipe manager for COMP2021 Software Development Practice Assignment (Part A & B)

## Requirements
- .NET 10 SDK

## Operations

### Build
`dotnet build`

### Test
`dotnet test`

### Run
`dotnet run --project RecipeManagement.Application`

## Projects

- `RecipeManagement.Core` : the `RecipeManager` implementation, models and the JSON loader
- `RecipeManagement.Application` : the console menu
- `RecipeManagement.Tests` : xUnit tests for Part A and Part B

## Part A/B Implementations

**Part A:**
- `Dictionary<int, Recipe>` Recipe Catalogue
- `List<string>` Shopping List
- `LinkedList<int>` Cooking Plan
- `Stack<int>` Removed Recipes
- `Queue<string>` Cooking Instructions

**Part B:**
- Case-insensitive LINQ searches (by title and ingredient)
- Protein report
- `SortedSet<int>` Saved Recipe
