using UnityEngine;
using VertigoDemo.Core;
using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    // A row of zone numbers around the current zone. The cells are laid out in the scene,
    // this only writes their numbers and colors.
    public class ZoneBarViewMono : MonoBehaviour, IZoneBarView
    {
        [SerializeField, HideInInspector] private ZoneCellViewMono[] _cells;
        [SerializeField, Min(0), Tooltip("Which cell, from the left, shows the current zone.")]
        private int _currentCellIndex = 3;
        [SerializeField, Range(0f, 1f), Tooltip("Zones already passed are drawn with this alpha.")]
        private float _passedAlpha = 0.35f;

        #region Public API

        public void Show(int zone, ZoneSchedule<ZoneTypeData> schedule)
        {
            // Early on the row starts at the first zone, so no cell is left empty.
            int firstZone = Mathf.Max(ZoneRules.FIRST_ZONE, zone - _currentCellIndex);
            for (int i = 0; i < _cells.Length; i++)
            {
                int cellZone = firstZone + i;
                Color color = schedule.For(cellZone).AccentColor;
                if (cellZone < zone)
                {
                    color.a *= _passedAlpha;
                }
                _cells[i].Show(cellZone, color, cellZone == zone);
            }
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _cells = GetComponentsInChildren<ZoneCellViewMono>(true);
        }
#endif
    }
}
