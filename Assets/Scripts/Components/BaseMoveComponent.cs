using UnityEngine;

public abstract class BaseMoveComponent : MonoBehaviour
{
    public abstract void Move(Vector3 direction, float speed);
}
