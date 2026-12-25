using System;
using System.Collections.Generic;
using DuAnMa.Gameplay;
using UnityEngine;

namespace DuAnMa.Physics
{
    // Gan tren KillZone. MatchManager quyet dinh viec tru mang va hoi sinh.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class FallDetector : MonoBehaviour
    {
        private readonly HashSet<Fighter> _reported = new HashSet<Fighter>();

        public event Action<Fighter> FighterFell;

        private void OnTriggerEnter(Collider other)
        {
            TryReportFall(other);
        }

        // Xu ly mot luot cham do Unity gui cho KillZone.
        public bool TryReportFall(Collider other)
        {
            if (!isActiveAndEnabled || other == null || !other.enabled ||
                other.isTrigger || !other.gameObject.activeInHierarchy)
            {
                return false;
            }

            BoxCollider zone = GetComponent<BoxCollider>();
            if (!zone.enabled || !zone.isTrigger)
            {
                return false;
            }

            // Cac collider con cung thuoc Rigidbody tren goc nhan vat.
            Rigidbody body = other.attachedRigidbody;
            if (body == null || !body.TryGetComponent(out Fighter fighter) ||
                !fighter.isActiveAndEnabled || fighter.IsRespawning || fighter.IsEliminated)
            {
                return false;
            }

            // Khoa theo nhan vat truoc khi gui su kien, ke ca khi ham nhan goi lai.
            Action<Fighter> handler = FighterFell;
            if (handler == null || !_reported.Add(fighter))
            {
                return false;
            }

            handler(fighter);
            return true;
        }

        // MatchManager goi ngay sau PlaceAt hoac ResetForMatch.
        // Tat nhan vat trong KillZone co the khong sinh OnTriggerExit.
        public void RearmAfterSpawn(Fighter fighter)
        {
            if (fighter != null && fighter.isActiveAndEnabled &&
                !fighter.IsRespawning && !fighter.IsEliminated)
            {
                _reported.Remove(fighter);
            }
        }
    }
}
