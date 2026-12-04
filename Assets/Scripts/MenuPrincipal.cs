using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelRecordes;
    public GameObject painelMoedas;

    private void Start()
    {
        painelRecordes.SetActive(false);
        painelMoedas.SetActive(false);
    }

    public void Jogar()
    {
        SceneManager.LoadScene("Fase1");
    }

    public void AbrirRecordes()
    {
        painelRecordes.SetActive(true);
    }

    public void AbrirMoedas()
    {
        Debug.Log("BOTÃO LOJA CLICADO!");

        painelMoedas.SetActive(true);

        LojaMoedas loja = painelMoedas.GetComponent<LojaMoedas>();

        if (loja != null)
        {
            Debug.Log("SCRIPT LOJAMOEDAS ENCONTRADO!");
            loja.AtualizarLoja();
        }
    }

    public void FecharPainel()
    {
        painelRecordes.SetActive(false);
        painelMoedas.SetActive(false);
    }

    public void Sair()
    {
        Application.Quit();
    }
}