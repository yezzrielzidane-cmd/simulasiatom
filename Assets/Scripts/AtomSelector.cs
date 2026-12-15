using UnityEngine;
using TMPro;

public class AtomSelector : MonoBehaviour
{
    public TMP_Text atomInfoText;

    public void SelectBoron()
    {
        atomInfoText.text =
            "INFORMASI ATOM\n" +
            "Nama: Boron\n" +
            "Simbol: B\n" +
            "Nomor Atom: 5\n" +
            "Proton: 5\n" +
            "Neutron: 6\n" +
            "Elektron: 5\n" +
            "Konfigurasi: 2, 3";
    }

    public void SelectBeryllium()
    {
        atomInfoText.text =
            "INFORMASI ATOM\n" +
            "Nama: Beryllium\n" +
            "Simbol: Be\n" +
            "Nomor Atom: 4\n" +
            "Proton: 4\n" +
            "Neutron: 5\n" +
            "Elektron: 4\n" +
            "Konfigurasi: 2, 2";
    }
}