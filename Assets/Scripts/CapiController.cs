
using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class ControleCapivara : MonoBehaviour
{
    public float velocidade = 7f;
    public float forcaPulo = 3.5f;
//    public float forcaPuloDano = 32f;

    public CinemachineCamera cameraCinemachine;

    private Rigidbody2D rb;
    private Animator anim;
    private BoxCollider2D colisor;

    private Vector2 tamanhoOriginal;
    private Vector2 offsetOriginal;

    [Header("Configurações de Abaixar")]
    public float alturaAbaixada = 0.5f;
    private bool estaAbaixada;

    [Header("Configurações de Chão")]
    public bool estaNoChao;
    public Transform groundCheck;
    public float raioCheck = 0.2f;
    public LayerMask oQueEChao;

    [Header("Coyote Time")]
    public float coyoteTime = 0.15f;
    private float coyoteTimeCounter;

    [Header("Configurações de Dano")]
    public bool estaMachucada;
    public float duracaoJanelaDano = 1.2f;
    public float forcaPuloDerrota = 22f;
    private float contadorDano;
    public LayerMask layerDosEspinhos;

    [Header("Derrota")]
    public MovimentoCenario movimentoCenario;
    public float duracaoAnimacaoDano = 0.6f;
    public float velocidadeQuedaDerrota = 5f;

    private bool emDerrota;
    private Camera cameraPrincipal;
    public static bool partidaEncerrada;

    void Start()
    {
        cameraPrincipal = Camera.main;

        partidaEncerrada = false;        

        if (movimentoCenario == null)
        {
            movimentoCenario = FindObjectOfType<MovimentoCenario>();
        }

        Time.timeScale = 1f;

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        colisor = GetComponent<BoxCollider2D>();

        rb.freezeRotation = true;

        tamanhoOriginal = colisor.size;
        offsetOriginal = colisor.offset;
    }

    void Update()
    {
        if (emDerrota) return;

        // ABAIXAR
        bool pressionouAbaixar =
            Input.GetKey(KeyCode.DownArrow) &&
            estaNoChao &&
            !estaMachucada;

        estaAbaixada = pressionouAbaixar;

        anim.SetBool("pAbaixada", estaAbaixada);

        if (estaAbaixada)
        {
            Vector2 novoTamanho = tamanhoOriginal;
            novoTamanho.y = tamanhoOriginal.y * alturaAbaixada;

            colisor.size = novoTamanho;

            Vector2 novoOffset = offsetOriginal;
            novoOffset.y -= (tamanhoOriginal.y - novoTamanho.y) / 2f;

            colisor.offset = novoOffset;
        }
        else
        {
            colisor.size = tamanhoOriginal;
            colisor.offset = offsetOriginal;
        }

        // DANO
        if (estaMachucada)
        {
            coyoteTimeCounter = 0f;

            contadorDano -= Time.deltaTime;

            if (contadorDano <= 0f && estaNoChao)
            {
                estaMachucada = false;
            }
        }
        else
        {
            // PULO
            if (!estaAbaixada &&
                Input.GetButtonDown("Jump") &&
                coyoteTimeCounter > 0f)
            {
                rb.linearVelocity = new Vector2(
                    0f,
                    forcaPulo
                );

                coyoteTimeCounter = 0f;
            }
        }

        // ANIMAÇÕES
        anim.SetFloat("pVelocidade", velocidade);
        anim.SetBool("pEstaNoChao", estaNoChao);
        anim.SetBool("pEstaMachucada", estaMachucada);

        if (estaNoChao && !estaMachucada)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (emDerrota) return;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        bool tocouNosEspinhos = Physics2D.OverlapCircle(
            groundCheck.position,
            raioCheck,
            layerDosEspinhos
        );

        if (tocouNosEspinhos && !estaMachucada)
        {
            if (tocouNosEspinhos && !estaMachucada)
            {
                IniciarDerrota();
                return;
            }
        }

        if (!estaMachucada)
        {
            estaNoChao = Physics2D.OverlapCircle(
                groundCheck.position,
                raioCheck,
                oQueEChao
            );
        }
        else
        {
            if (contadorDano < 0.3f && rb.linearVelocity.y < 0f)
            {
                estaNoChao = Physics2D.OverlapCircle(
                    groundCheck.position,
                    raioCheck,
                    oQueEChao
                );
            }
            else
            {
                estaNoChao = false;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, raioCheck);
        }
    }

    private void IniciarDerrota()
    {
        if (emDerrota) return;

        emDerrota = true;
        partidaEncerrada = true;
        
        if (cameraCinemachine != null)
        {
            var alvo = cameraCinemachine.Target;
            alvo.TrackingTarget = null;
            cameraCinemachine.Target = alvo;
        }

        estaMachucada = true;
        rb.linearVelocity = new Vector2(0f, forcaPuloDerrota);
        estaAbaixada = false;

        anim.SetBool("pEstaMachucada", true);
        anim.SetTrigger("tDano");

        if (movimentoCenario != null)
        {
            movimentoCenario.PararCenario();
        }

        StartCoroutine(ExecutarQuedaDerrota());
    }

    private IEnumerator ExecutarQuedaDerrota()
    {
        yield return new WaitForSeconds(duracaoAnimacaoDano);

        colisor.enabled = false;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;

        // A gravidade fará a capivara cair naturalmente
        // depois do impulso inicial para cima.

        while (transform.position.y > -30f)
        {
            yield return null;
        }

        Debug.Log("FIM DE JOGO");

        Time.timeScale = 0f;
    }
}
