# Updating blueprint recipes

`Pos/BlueprintRecipes.cs` is generated from Space Engineers' vanilla block
definitions. After a game update, regenerate the compressed catalog with:

```sh
python3 tools/generate_blueprint_recipes.py \
  "~/.local/share/Steam/steamapps/common/SpaceEngineers/Content/Data/CubeBlocks" \
  Pos/BlueprintRecipes.cs
```

To check whether the checked-in catalog matches the installed game data without
changing the file, add `--check` to the command.

The generator uses only Python's standard library. It combines repeated
component entries, sorts and prefix-compresses complete block definition IDs,
and keeps the component list and compact recipe data synchronized. Empty
vanilla subtypes are represented by `(null)`, matching the ID reported by the
projector API. The encoded catalog is emitted as one C# string literal for
compatibility with MDK2 compression. If an updated game definition contains a
conflicting recipe for an existing block ID, generation stops and identifies
the conflict instead of silently choosing one.