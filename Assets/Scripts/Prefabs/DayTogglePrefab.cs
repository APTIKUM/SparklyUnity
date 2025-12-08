using System;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.SceneManagers
{
    public class DayTogglePrefab : MonoBehaviour
    {
        private DateTime _date;

        public DateTime Date {
            get => _date;
            set
            {
                _date = value;
                _dateText.text = _date.Day.ToString();
            }
        }

        [SerializeField] private TMP_Text _dateText;

    }
}

