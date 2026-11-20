using System.Collections.Generic;
using UnityEngine;

public enum NavalUnitType
{
    Caravel,
    Merchantman,
    Galleon,
    Privateer,
    Frigate,
    ManOWar
}

public class NavalUnit : Unit
{
    [SerializeField]
    private NavalUnitType navalUnitType;
    public NavalUnitType NavalUnitType { get { return navalUnitType; } set { navalUnitType = value; } }

    [SerializeField]
    private bool armed = false;

    [SerializeField]
    private int cargoHoldNum;
    public int CargoHoldNum { get { return cargoHoldNum; } }

    [SerializeField]
    private List<LandUnit> passengers = new List<LandUnit>();
    public List<LandUnit> Passengers { get { return passengers; } set { passengers = value; } }

    [SerializeField]
    private GameObject passengerParent;
    public GameObject PassengerParent { get { return passengerParent; } }

    [SerializeField]
    private List<Cargo> cargoList = new List<Cargo>();
    public List<Cargo> CargoList { get { return cargoList; } set { cargoList = value; } }

    public void UnitInit(GameManager gameMgr, Faction fact, NavalUnitData data)
    {
        base.gameMgr = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.shipIcon;

        navalUnitType = data.navalUnitType;
        armed = data.armed;
        cargoHoldNum = data.cargoHoldNum;
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        base.PrepareMoveToHex(targetHex);

        if (targetHex.HexType != HexType.Ocean)
        {
            if (targetHex.HasTown)
            {
                if (targetHex.Town.Faction != gameMgr.PlayerFaction)
                    StayOnHex(curHex);
            }
            else //No Town
                StayOnHex(curHex);
        }
    }

    public override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);

        foreach (LandUnit passenger in passengers)
        {
            //Remove passenger from old ocean hex
            passenger.CurHex.UnitsInHex.Remove(passenger);
            //Add passenger to new ocean hex
            hex.UnitsInHex.Add(passenger);

            passenger.CurHex = hex;
            passenger.CurPos = hex.Pos;
        }

        gameMgr.CheckUnmetFaction(this);

        gameMgr.CheckShipToEurope();

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFoundNewLand(hex);

        if (destinationHex != null)
            CheckMoveToDestination();
    }

    public int AddCargo(int id, Cargo newCargo)
    {
        if (newCargo == null || newCargo.Quantity <= 0) return 0;
        if (id < 0 || id >= cargoHoldNum) return newCargo.Quantity;
        int accepted;
        if (id < cargoList.Count)
        {
            var existing = cargoList[id];
            if (existing.ProductID != newCargo.ProductID) return newCargo.Quantity;
            accepted = Mathf.Min(newCargo.Quantity, Mathf.Max(0, 100 - existing.Quantity));
            existing.Quantity += accepted;
        }
        else
        {
            if (cargoList.Count + passengers.Count >= cargoHoldNum) return newCargo.Quantity;
            accepted = Mathf.Min(100, newCargo.Quantity);
            cargoList.Add(new Cargo(newCargo.ProductID, accepted));
        }
        return newCargo.Quantity - accepted;
    }
}
