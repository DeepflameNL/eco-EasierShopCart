namespace DF.EasierShopCart
{
    using Eco.Core.Plugins.Interfaces;

    public class DeepflameModInitializer : IModInit
    {
        public static ModRegistration Register()
        {
            return new ModRegistration()
            {
                ModName = "DF_EasierShopCart",
                ModDescription =
                    "A mod that reduces the material cost of the shop cart to make it a little easier to craft it during the early game.",
                ModDisplayName = "[DF] Easier Shop Cart",
            };
        }
    }
}
