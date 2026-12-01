using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    void Start(){
        Debug.Log("O gerenciador está ativo");
    }    

    public void CarregarFase1(){
        SceneManager.LoadScene("Fase1");
    }
}
