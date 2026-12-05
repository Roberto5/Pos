#!/usr/bin/env python3
import argparse
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


COMPONENT_ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_"
BASE36 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def local_name(tag):
    return tag.rsplit("}", 1)[-1]


def csharp_string(value):
    escaped = (
        value.replace("\\", "\\\\")
        .replace('"', '\\"')
        .replace("\r", "\\r")
        .replace("\n", "\\n")
        .replace("\t", "\\t")
    )
    return '"' + escaped + '"'


def load_recipes(cube_blocks_dir):
    recipes = {}
    origins = {}

    for path in sorted(cube_blocks_dir.rglob("*.sbc")):
        try:
            root = ET.parse(path).getroot()
        except ET.ParseError as error:
            raise ValueError("Cannot parse {}: {}".format(path, error))

        for definition in root.iter():
            children = {local_name(child.tag): child for child in definition}
            id_node = children.get("Id")
            components_node = children.get("Components")
            if id_node is None or components_node is None:
                continue

            definition_id = {
                local_name(child.tag): (child.text or "").strip()
                for child in id_node
            }
            subtype = definition_id.get("SubtypeId", "")
            type_id = definition_id.get("TypeId")
            if not type_id:
                continue
            builder_type = (
                type_id
                if type_id.startswith("MyObjectBuilder_")
                else "MyObjectBuilder_" + type_id
            )
            block_id = "{}/{}".format(
                builder_type, subtype if subtype else "(null)"
            )

            recipe = {}
            for component in components_node:
                if local_name(component.tag) != "Component":
                    continue
                component_subtype = component.attrib.get("Subtype")
                count = component.attrib.get("Count")
                if component_subtype and count is not None:
                    amount = int(count)
                    if amount < 0:
                        raise ValueError(
                            "Negative component count for {} in {}".format(block_id, path)
                        )
                    recipe[component_subtype] = recipe.get(component_subtype, 0) + amount

            if not recipe:
                continue

            if block_id in recipes and recipes[block_id] != recipe:
                raise ValueError(
                    "Conflicting recipes for block ID {!r} in {} and {}".format(
                        block_id, origins[block_id], path
                    )
                )
            recipes[block_id] = recipe
            origins[block_id] = path

    if not recipes:
        raise ValueError("No block recipes found in {}".format(cube_blocks_dir))
    return recipes


def encode_recipes(recipes):
    components = sorted(
        {component for recipe in recipes.values() for component in recipe}
    )
    if len(components) > len(COMPONENT_ALPHABET):
        raise ValueError(
            "The catalog has {} component types; the compact format supports at most {}."
            .format(len(components), len(COMPONENT_ALPHABET))
        )

    component_indexes = {
        component: index for index, component in enumerate(components)
    }
    previous_block_id = ""
    records = []

    for block_id, recipe in sorted(recipes.items()):
        if any(character in block_id for character in ":;."):
            raise ValueError(
                "Block ID contains a reserved catalog character: {!r}".format(block_id)
            )

        prefix_length = 0
        max_prefix = min(len(previous_block_id), len(block_id))
        while (
            prefix_length < max_prefix
            and previous_block_id[prefix_length] == block_id[prefix_length]
        ):
            prefix_length += 1
        if prefix_length >= 36 * 36:
            raise ValueError("Block ID prefix is too long: {!r}".format(block_id))

        encoded_components = []
        for component, amount in sorted(recipe.items()):
            if amount < 36:
                encoded_amount = BASE36[amount]
            else:
                encoded_amount = "[{}]".format(amount)
            encoded_components.append(
                COMPONENT_ALPHABET[component_indexes[component]] + encoded_amount
            )

        records.append(
            BASE36[prefix_length // 36]
            + BASE36[prefix_length % 36]
            + block_id[prefix_length:]
            + ":"
            + ".".join(encoded_components)
            + ";"
        )
        previous_block_id = block_id

    return components, "".join(records)


def render_source(components, encoded_recipes):
    component_lines = ",\n            ".join(
        csharp_string(component) for component in components
    )
    encoded_literal = csharp_string(encoded_recipes)

    return """using System;
using System.Collections.Generic;

namespace IngameScript
{
    static class BlueprintRecipes
    {
        static readonly string[] ComponentTypes = new string[]
        {
            %s
        };

        // Generated from vanilla CubeBlocks definitions; do not edit this table by hand.
        const string EncodedRecipes = %s;

        static readonly Dictionary<string, int[]> Recipes = DecodeRecipes();

        public static bool TryGetRecipe(string blockSubtype, out int[] recipe)
        {
            return Recipes.TryGetValue(blockSubtype, out recipe);
        }

        public static string GetComponentSubtype(int componentIndex)
        {
            return ComponentTypes[componentIndex];
        }

        static Dictionary<string, int[]> DecodeRecipes()
        {
            Dictionary<string, int[]> recipes = new Dictionary<string, int[]>();
            string previousSubtype = string.Empty;
            int cursor = 0;

            while (cursor < EncodedRecipes.Length)
            {
                int prefixLength = DecodeDigit(EncodedRecipes[cursor]) * 36
                    + DecodeDigit(EncodedRecipes[cursor + 1]);
                cursor += 2;

                int recipeSeparator = EncodedRecipes.IndexOf(':', cursor);
                string subtype = previousSubtype.Substring(0, prefixLength)
                    + EncodedRecipes.Substring(cursor, recipeSeparator - cursor);
                cursor = recipeSeparator + 1;

                List<int> components = new List<int>();
                while (EncodedRecipes[cursor] != ';')
                {
                    int componentIndex = DecodeComponentIndex(EncodedRecipes[cursor]);
                    cursor++;

                    int amount;
                    if (EncodedRecipes[cursor] == '[')
                    {
                        int amountEnd = EncodedRecipes.IndexOf(']', cursor);
                        amount = int.Parse(EncodedRecipes.Substring(cursor + 1, amountEnd - cursor - 1));
                        cursor = amountEnd + 1;
                    }
                    else
                    {
                        amount = DecodeDigit(EncodedRecipes[cursor]);
                        cursor++;
                    }

                    components.Add(componentIndex);
                    components.Add(amount);
                    if (EncodedRecipes[cursor] == '.')
                    {
                        cursor++;
                    }
                }

                recipes.Add(subtype, components.ToArray());
                previousSubtype = subtype;
                cursor++;
            }

            return recipes;
        }

        static int DecodeDigit(char value)
        {
            if (value >= '0' && value <= '9')
            {
                return value - '0';
            }

            return value - 'A' + 10;
        }

        static int DecodeComponentIndex(char value)
        {
            if (value >= 'A' && value <= 'Z')
            {
                return value - 'A';
            }
            if (value >= 'a' && value <= 'z')
            {
                return value - 'a' + 26;
            }
            if (value >= '0' && value <= '9')
            {
                return value - '0' + 52;
            }

            return value == '-' ? 62 : 63;
        }
    }
}
""" % (component_lines, encoded_literal)


def main():
    parser = argparse.ArgumentParser(
        description="Generate the compressed vanilla blueprint recipe catalog."
    )
    parser.add_argument(
        "cube_blocks_dir",
        type=Path,
        help="Path to Space Engineers Content/Data/CubeBlocks",
    )
    parser.add_argument(
        "output",
        type=Path,
        help="Path to Pos/BlueprintRecipes.cs",
    )
    parser.add_argument(
        "--check",
        action="store_true",
        help="Fail if the output file differs from the generated catalog.",
    )
    args = parser.parse_args()

    if not args.cube_blocks_dir.is_dir():
        parser.error("CubeBlocks directory does not exist: {}".format(args.cube_blocks_dir))

    try:
        recipes = load_recipes(args.cube_blocks_dir)
        components, encoded_recipes = encode_recipes(recipes)
        source = render_source(components, encoded_recipes)
    except (OSError, ValueError, ET.ParseError) as error:
        print(error, file=sys.stderr)
        return 1

    if args.check:
        if not args.output.is_file() or args.output.read_text(encoding="utf-8") != source:
            print("{} is out of date; regenerate it with this script.".format(args.output), file=sys.stderr)
            return 1
        print("Recipe catalog is up to date: {} block IDs.".format(len(recipes)))
        return 0

    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(source, encoding="utf-8")
    print(
        "Generated {} block IDs and {} component types in {}.".format(
            len(recipes), len(components), args.output
        )
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())
