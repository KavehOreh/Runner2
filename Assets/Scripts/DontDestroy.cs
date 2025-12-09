using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    void Awake()
    {
        GameObject[] objc = GameObject.FindGameObjectsWithTag("Music");

        if (objc.Length > 1)
        {
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);//сохранение игрового объекта при переключении сцены
    }
}
