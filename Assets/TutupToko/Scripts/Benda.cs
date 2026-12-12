using UnityEngine;

namespace TutupToko
{
    public class Benda : MonoBehaviour
    {
        public enum Jenis { Stok, Bel, Kunci, Lampu, Pintu, Gembok, Catatan, Kait, Sapu, Kertas, Layar, Pendingin, Minum, Hadiah }
        public Jenis jenis;
        public Transform[] kaleng;
        public int Count { get; private set; }
        public bool Complete => Count == kaleng.Length;

        public void CountOne()
        {
            if (Complete) return;
            kaleng[Count++].localPosition += Vector3.up * .045f + Vector3.back * .065f;
        }
    }
}
