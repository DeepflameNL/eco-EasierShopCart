namespace Eco.Mods.TechTree
{
    using Eco.Gameplay.Items.Recipes;
    using Eco.Shared.Utils;
    using System;

    public partial class WoodShopCartRecipe
    {
        partial void ModsPreInitialize()
        {
            int ingredientIndex = this.Recipes[0].Ingredients.IndexOf(ingredient => ingredient.InnerName == "Lumber");
            if (ingredientIndex != -1)
            {
                this.Recipes[0].Ingredients[ingredientIndex] = new IngredientElement("WoodBoard", 40, typeof(BasicEngineeringSkill));
            }
        }
    }
}
