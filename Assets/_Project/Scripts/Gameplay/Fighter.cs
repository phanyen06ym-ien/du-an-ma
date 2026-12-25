using System;
using DuAnMa.Match;
using UnityEngine;

namespace DuAnMa.Gameplay
{
    // Gan tren doi tuong goc co Rigidbody cua moi nhan vat.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Fighter : MonoBehaviour
    {
        [SerializeField, Tooltip("Player cho nguoi choi, Opponent cho doi thu")]
        private Side _side;

        private enum State
        {
            OnArena,
            Respawning,
            Eliminated
        }

        private State _state = State.OnArena;

        public Side Side => _side;
        public bool IsRespawning => _state == State.Respawning;
        public bool IsEliminated => _state == State.Eliminated;

        // MatchManager kiem tra trang thai truoc khi tru mang va tu dem thoi gian cho.
        public void BeginRespawn()
        {
            if (_state != State.OnArena)
            {
                return;
            }

            // Khoa truoc khi tat de cac thong bao tiep theo thay dung trang thai.
            _state = State.Respawning;
            gameObject.SetActive(false);
        }

        public void Eliminate()
        {
            _state = State.Eliminated;
            gameObject.SetActive(false);
        }

        // Lenh hoi sinh den muon khong the dua nguoi da het mang tro lai san.
        public void PlaceAt(Transform spawnPoint)
        {
            if (!IsEliminated)
            {
                MoveToSpawn(spawnPoint);
            }
        }

        // Chi MatchManager goi khi bat dau tran moi, ke ca sau khi bi loai.
        public void ResetForMatch(Transform spawnPoint)
        {
            MoveToSpawn(spawnPoint);
        }

        private void MoveToSpawn(Transform spawnPoint)
        {
            if (spawnPoint == null)
            {
                throw new ArgumentNullException(nameof(spawnPoint));
            }

            Rigidbody body = GetComponent<Rigidbody>();
            _state = State.OnArena;

            if (gameObject.activeSelf)
            {
                body.position = spawnPoint.position;
                body.rotation = spawnPoint.rotation;
            }
            else
            {
                // Dat dung vi tri truoc khi bat lai collider va PlayerMovement.
                transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
                gameObject.SetActive(true);
            }

            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.WakeUp();
            }
        }
    }
}
