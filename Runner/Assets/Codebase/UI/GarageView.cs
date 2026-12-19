using System;
using Codebase.Data;
using CodeBase.Logic.Player;
using UnityEngine;
using static CodeBase.UI.UiKit;
using static CodeBase.UI.SpringKit;

namespace CodeBase.UI
{
    internal sealed class GarageView
    {
        private readonly RectTransform _root;
        private readonly PlayerVehicle _vehicle;
        private readonly PlayerProgress _progress;
        private readonly Action _save;
        private readonly GarageStage _stage;
        private RectTransform _details;
        private int _number;

        private GarageView(Transform hud, PlayerVehicle vehicle, PlayerProgress progress, Action save)
        {
            _vehicle = vehicle;
            _progress = progress;
            _save = save;
            _stage = GarageStage.Open(Camera.main);
            _root = Overlay(hud,"Showroom",0);
        }

        public static void Show(Transform hud, PlayerVehicle vehicle, PlayerProgress progress, Action save, Action back)
        {
            var view = new GarageView(hud,vehicle,progress,save);
            var menu = Box(view._root,"Back",-738,414,242,98);
            Key(menu,CandyFace.Style.Tile,() =>
            {
                UnityEngine.Object.Destroy(view._stage.gameObject);
                Clear(view._root);
                back();
            });
            Caption(menu,"<  Menu",0,2,46,Cocoa,218);
            view.Preview(progress.SelectedCar);
        }

        private void Preview(int number)
        {
            if (_details != null) Clear(_details);
            _number = (number-1+_vehicle.CarCount)%_vehicle.CarCount+1;
            _vehicle.BeginAttempt(_number);
            _stage.Frame(_vehicle.transform);
            _vehicle.GetComponent<HeroMove>().enabled = false;
            var car = _vehicle.GetCar(_number);
            bool available = car.RequiredStars <= _progress.Campaign.Stars;
            bool selected = _progress.SelectedCar == _number;
            _details = Box(_root,"Details",-548,-55,588,728);
            Plate(_details,CandyFace.Style.Tile);
            Icon(_details,1,-137,275,143);
            Caption(_details,"Garage",57,279,68,Cocoa,276);
            Caption(_details,$"Car {_number:00}",0,130,72,Cocoa,280);
            Arrow("Previous car","<",-209,-1);
            Arrow("Next car",">",209,1);
            Caption(_details,car.Hearts == 1 ? "1 heart" : $"{car.Hearts} hearts",0,20,44,0xb93942,445);
            Caption(_details,car.RequiredStars == 0 ? "Starter" : $"Unlock at {car.RequiredStars} stars",
                0,-53,38,Cocoa,470);
            Icon(_details,3,-110,-133,68);
            Caption(_details,$"{_progress.Campaign.Stars} / 48",32,-134,42,Cocoa,208);
            Selector(available,selected);
        }

        private void Arrow(string name, string symbol, int x, int direction)
        {
            var key = Box(_details,name,x,130,116,105);
            Key(key,CandyFace.Style.Drive,()=>Preview(_number+direction));
            Caption(key,symbol,0,3,64,Cocoa,96);
        }

        private void Selector(bool available, bool selected)
        {
            var key = Box(_details,"Select car",0,-249,449,118);
            bool active = available && !selected;
            Key(key,active ? CandyFace.Style.Drive : CandyFace.Style.Ribbon,active ? Select : null);
            string status = !available ? "Locked" : selected ? "Selected" : "Select";
            Caption(key,status,0,3,53,selected ? 0x24734f : Cocoa,400);
        }

        private void Select()
        {
            _progress.SelectedCar = _number;
            _save();
            Preview(_number);
        }
    }
}
