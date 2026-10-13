using UnityEngine;

public class ZonaPenurunan : MonoBehaviour
{
    public GameObject van;

    public bool VanDiZona()
    {
        return vanDiZona;
    }

    private bool vanDiZona = false;

    void OnTriggerEnter(Collider other)
    {
        if (van != null &&
            (other.gameObject == van ||
             other.transform.IsChildOf(van.transform)))
        {
            vanDiZona = true;
            Debug.Log("Van memasuki zona penurunan.");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (van != null &&
            (other.gameObject == van ||
             other.transform.IsChildOf(van.transform)))
        {
            vanDiZona = false;
            Debug.Log("Van keluar dari zona penurunan.");
        }
    }
}
