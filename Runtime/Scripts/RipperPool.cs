using UnityEngine;

namespace Adri888
{
    using static Adri888Core;

    public class RipperPool : MonoBehaviour
    {
        //[SerializeField] private FleshRipper ripperPrefab;
        //private Pool<FleshRipper> poolRipper;

        void Start()
        {
            //gameManager.OnSpawnRipper += SpawnRipper;
            //gameManager.OnRequestKillAllRippers += KillAllRippers;
            //poolRipper = new(ripperPrefab, 3);
            //poolRipper.Return(f);
        }

        void OnDestroy()
        {
            //gameManager.OnSpawnRipper -= SpawnRipper;
            //gameManager.OnRequestKillAllRippers -= KillAllRippers;
        }

        //private void SpawnRipper(Vector3 pos) => Instantiate(ripperPrefab, pos, Quaternion.identity);
        //private void SpawnRipper(Vector3 pos) => poolRipper.Get(pos);
    }
}