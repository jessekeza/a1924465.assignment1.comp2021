# Design

## 1. Saved recipe collection

Saved Recipe Collection: I used `SortedSet<int>` for `_savedRecipes` in `RecipeManager` to store the IDs of saved recipes. The feature required four operations: add without duplicates, remove, check/validate existence, and return all. A set suited the collection profile because it can only hold each value only once, enforcing uniqueness. `Add` returns a `boolean` result of `false` when ID is already saved, in turn meaning `AddSavedRecipe` needs no separate duplicate check. `Remove` and `Contains` features map directly onto `RemoveSavedRecipe` and `IsRecipeSaved`, which return a `boolean` outcome.

`SortedSet<>` was chosen over other variants (such as `List<int>`) for its non-duplicate enforcement and it keeping the IDs in ascending order. Duplicate prevention is a requirement of the feature, and the set collection handles it itself. Ordering isn't required by the specification, so the output from `GetSavedRecipes` is a side benefit. In scope of time complexity, I favoured `SortedSet<int>` as opposed to others as it costs O(log n), which is faster than an O(n) scan a list would need for duplicate and existence checks. A `HashSet<int>` would be more viable in regards to speed, but I accepted the cost deficit in return for the ordering, which is negligible for a small list.


## 2. Integration

The Part B features are implemented inside `RecipeManager` and build on the Part A catalogue. `SearchByTitle`, `SearchByIngredient` and `GetHighestProteinRecipes` run LINQ queries over `_recipes.Values`, the dictionary created in the constructor and appended upon by `AddRecipe`. `AddSavedRecipe` calls the Part A `FindRecipe` method, so only recipes that exist can be saved, and the saved set holds IDs only. The Part A collections and their corresponding tests are unchanged. A workflow test to integrate the two, runs an ingredient search and the protein report, saves and removes a recipe, and confirms the integration was successful.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Key is hashed to find the recipe directly, so the dictionary does not have to scan through recipes |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe is visited once, following node references from the front, because `LinkedList` has no index to jump to. |
| Complete next instruction | Queue | O(1) | `Dequeue` removes the item at the front, so the cost does not depened on how many instructions remain. |
| LINQ title/ingredient search | Recipe collection | O(n) | The `Where` portion of the query causes it to inspect each recipe once. The ingredient search also scans each recipe's ingredient lines. |
| Check whether a recipe is saved | SortedSet | O(log n) | `SortedSet` is a self-balancing tree, so `Contains` isn't required to scan every saved ID, instead following a single path from the root. |
