using UnityEngine;

/// <summary>The final eight-resource normal-yield formula in DOC Week 7.</summary>
public static class YieldRules
{
    public const int RawProductCount = 8;
    public const int ProductCount = 16;

    public static int NormalYield(Hex hex, int id)
    {
        if (hex == null || id < 0 || id >= RawProductCount) return 0;
        int value = hex.GetResourcePotential(id);
        if (id == 4 || id == 5) { if (!hex.HasForest) value = 0; }
        else if (hex.HasForest) value -= 2;
        if (hex.HasTown) value = Mathf.CeilToInt(value / 2f);
        return Mathf.Max(0, value);
    }

    public static int FieldYield(Hex hex, int id, LandUnit worker)
    {
        int baseYield = NormalYield(hex, id);
        return baseYield > 0 && SpecialistProduct(hex, worker) == id ? baseYield * 2 : baseYield;
    }

    internal static int SpecialistProduct(Hex hex, LandUnit landUnit)
    {
        if (landUnit == null)
            return -1;

        int productID = -1;

        switch (landUnit.LandUnitType)
        {
            case LandUnitType.Farmers:
                if (hex.HexType != HexType.Ocean)
                    productID = 0;//Corn
                break;
            case LandUnitType.Fishermen:
                if (hex.HexType == HexType.Ocean)
                    productID = 0;//Fish
                break;
            case LandUnitType.SugarPlanters:
                productID = 1;
                break;
            case LandUnitType.TobaccoPlanters:
                productID = 2;
                break;
            case LandUnitType.CottonPlanters:
                productID = 3;
                break;
            case LandUnitType.FurTrappers:
                productID = 4;
                break;
            case LandUnitType.Lumberjacks:
                productID = 5;
                break;
            case LandUnitType.OreMiners:
                productID = 6;
                break;
            case LandUnitType.SilverMiners:
                productID = 7;
                break;
            case LandUnitType.Ranchers:
                productID = 8;
                break;
            case LandUnitType.RumDistillers:
                productID = 9;
                break;
            case LandUnitType.Tobacconists:
                productID = 10;
                break;
            case LandUnitType.CottonWeavers:
                productID = 11;
                break;
            case LandUnitType.FurTraders:
                productID = 12;
                break;
            case LandUnitType.Blacksmiths:
                productID = 14;
                break;
            case LandUnitType.Gunsmiths:
                productID = 15;
                break;
            case LandUnitType.Carpenters:
                productID = 16;//Hammers
                break;
            case LandUnitType.FirebrandPreachers:
                productID = 17;//Crosses
                break;
            case LandUnitType.Statesmen:
                productID = 18;//Bells
                break;
        }
        return productID;
    }
}
