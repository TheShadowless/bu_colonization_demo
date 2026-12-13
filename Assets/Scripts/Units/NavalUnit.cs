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
        MovePassengerLocations(hex);

        gameMgr.CheckUnmetFaction(this);

        gameMgr.CheckShipToEurope();

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFoundNewLand(hex);

        if (destinationHex != null)
            CheckMoveToDestination();
    }

    public void LeaveMap()
    {
        if (gameMgr.CurUnit == this || gameMgr.CurUnit is LandUnit selectedPassenger && selectedPassenger.TransportShip == this)
            gameMgr.CurUnit = null;
        CurHex?.UnitsInHex.Remove(this);
        CurHex = null;
        isMoving = false;
        targetHex = null;
        UnitStatus = UnitStatus.Hidden;
        MovePassengerLocations(null);
        gameObject.SetActive(false);
    }

    public void ArriveOnMap(Hex hex)
    {
        CurHex?.UnitsInHex.Remove(this);
        SetupPosition(hex);
        transform.position = CurPos;
        UnitStatus = UnitStatus.None;
        hex.UnitsInHex.Add(this);
        MovePassengerLocations(hex);
        gameObject.SetActive(true);
    }

    public LandUnit[] DisembarkPassengers()
    {
        var arriving = passengers.ToArray();
        passengers.Clear();
        foreach (var passenger in arriving)
            passenger.Disembark();
        return arriving;
    }

    private void MovePassengerLocations(Hex hex)
    {
        foreach (LandUnit passenger in passengers)
        {
            passenger.CurHex?.UnitsInHex.Remove(passenger);
            if (hex == null)
            {
                passenger.CurHex = null;
                passenger.gameObject.SetActive(false);
                continue;
            }
            passenger.SetupPosition(hex);
            passenger.transform.position = hex.Pos;
            hex.UnitsInHex.Add(passenger);
        }
    }

    public int FreeHolds => Mathf.Max(0, cargoHoldNum - cargoList.Count - passengers.Count);

    public int CargoSpace(int hold, int product)
    {
        if (hold < 0 || hold >= cargoHoldNum) return 0;
        if (hold >= cargoList.Count)
            return FreeHolds > 0 ? 100 : 0;
        var existing = cargoList[hold];
        return existing.ProductID == product ? Mathf.Max(0, 100 - existing.Quantity) : 0;
    }

    public int AddCargo(int id, Cargo newCargo)
    {
        if (newCargo == null || newCargo.Quantity <= 0) return 0;
        int accepted = Mathf.Min(newCargo.Quantity, CargoSpace(id, newCargo.ProductID));
        if (accepted == 0) return newCargo.Quantity;
        if (id < cargoList.Count) cargoList[id].Quantity += accepted;
        else cargoList.Add(new Cargo(newCargo.ProductID, accepted));
        return newCargo.Quantity - accepted;
    }
}
