using UnityEngine;

public class Chair : MonoBehaviour
{
    [Tooltip("Otururken kameranın duracağı yer ve bakacağı yön")]
    public Transform seatView;

    public PlayerSitting Sitter { get; set; }
}
