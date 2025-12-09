using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwap : MonoBehaviour
{
    private void OnGUI() //отображение граф. интерфейса
    {
        int xCenter = (Screen.width / 2); //вычисление координаты середины экрана
        int yCenter = 20;//отступ
        int width = 120;//ширина кнопки
        int heigth = 40; //высота кнопки

        GUIStyle fontSize = new GUIStyle(GUI.skin.GetStyle("button")); fontSize.fontSize = 20; //новый стиль кнопки.Размер

        Scene scene = SceneManager.GetActiveScene();

        if (scene.name == "Menu")
        {
            if (GUI.Button(new Rect(xCenter - width / 2, yCenter - heigth / 2, width, heigth), "Play", fontSize))
            {
                SceneManager.LoadScene("Game");

            }
            else
            {
                if (GUI.Button(new Rect(xCenter - width / 2, yCenter - heigth / 2, width, heigth), "Menu", fontSize))
                {
                    SceneManager.LoadScene("Menu");

                }

            }
        }
    }
}


