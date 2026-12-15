using System;
using Codebase.Data;
using CodeBase.Logic.Player;
using UnityEngine;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    internal sealed class GarageView
    {
        private readonly RectTransform _root;
        private readonly PlayerVehicle _vehicle;
        private readonly PlayerProgress _progress;
        private readonly Action _save;
        private RectTransform _details;
        private int _number;

        private GarageView(Transform hud, PlayerVehicle vehicle, PlayerProgress progress, Action save)
        {
            _vehicle = vehicle;
            _progress = progress;
            _save = save;
            _root = Overlay(hud,"Showroom",0);
        }

        public static void Show(Transform hud, PlayerVehicle vehicle, PlayerProgress progress, Action save, Action back)
        {
            var view = new GarageView(hud,vehicle,progress,save);
            var camera = Camera.main;
            camera.fieldOfView = 42f;
            camera.transform.position = new Vector3(5,3.6f,-5.3f);
            camera.transform.LookAt(Vector3.up*.8f);
            camera.transform.Rotate(0,-14,0,Space.World);
            ActionKey(view._root,"Back","<  MENU",-719,410,250,() =>
            {
                Clear(view._root);
                back();
            });
            view.Preview(progress.SelectedCar);
        }

        private void Preview(int number)
        {
            if (_details != null) Clear(_details);
            _number = (number-1+_vehicle.CarCount)%_vehicle.CarCount+1;
            _vehicle.BeginAttempt(_number);
            _vehicle.GetComponent<HeroMove>().enabled = false;
            var car = _vehicle.GetCar(_number);
            bool available = car.RequiredStars <= _progress.Campaign.Stars;
            bool selected = _progress.SelectedCar == _number;
            _details = Box(_root,"Details",-540,-55,620,741);
            Paint(_details,Night,245);
            Label(_details,"G A R A G E",0,290,34,Gold);
            Label(_details,$"CAR  {_number:00}",0,169,77).fontStyle = FontStyle.BoldAndItalic;
            ActionKey(_details,"Previous car","<",-231,169,109,()=>Preview(_number-1));
            ActionKey(_details,"Next car",">",231,169,109,()=>Preview(_number+1));
            Label(_details,car.Hearts == 1 ? "1 HEART" : $"{car.Hearts} HEARTS",0,42,42,Coral);
            Label(_details,car.RequiredStars == 0 ? "STARTER" : $"UNLOCK AT  {car.RequiredStars}  STARS",0,-55,31,Muted);
            Label(_details,$"YOU HAVE  {_progress.Campaign.Stars}  STARS",0,-121,30,Mint);
            ActionKey(_details,"Select car",!available ? "LOCKED" : selected ? "SELECTED" : "SELECT",
                0,-245,458,available && !selected ? Select : null,available && !selected,113);
        }

        private void Select()
        {
            _progress.SelectedCar = _number;
            _save();
            Preview(_number);
        }
    }
}
