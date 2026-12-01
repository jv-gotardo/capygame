
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CicloDiaNoite : MonoBehaviour
{
    [Header("Referências")]
    public Camera cameraPrincipal;
    public Light2D luzGlobal;

    public Transform sol;
    public Transform lua;
    public SpriteRenderer estrelas;

    [Header("Duração do ciclo")]
    public float duracaoDia = 120f;
    public float duracaoNoite = 180f;

    [Header("Iluminação")]
    public Color corDia = new Color(1f, 0.96f, 0.85f);
    public Color corEntardecer = new Color(1f, 0.55f, 0.3f);
    public Color corNoite = new Color(0.2f, 0.25f, 0.5f);
    public Color corAmanhecer = new Color(1f, 0.55f, 0.4f);

    public float intensidadeDia = 1f;
    public float intensidadeNoite = 0.3f;

    [Header("Céu")]
    public Color ceuDia = new Color(0.4f, 0.7f, 1f);
    public Color ceuEntardecer = new Color(1f, 0.4f, 0.25f);
    public Color ceuNoite = new Color(0.025f, 0.035f, 0.12f);
    public Color ceuAmanhecer = new Color(1f, 0.5f, 0.35f);

    [Header("Trajetória")]
    public float alturaTrajetoria = 4f;
    public float margemHorizontal = 2f;

    private float tempoCiclo;
    private float duracaoCiclo;

    void Start()
    {
        duracaoCiclo = duracaoDia + duracaoNoite;

        tempoCiclo = 0f;

        if (estrelas != null)
        {
            Color cor = estrelas.color;
            cor.a = 0f;
            estrelas.color = cor;
        }

        AtualizarCiclo();
    }

    void Update()
    {
        tempoCiclo += Time.deltaTime;

        if (tempoCiclo >= duracaoCiclo)
        {
            tempoCiclo %= duracaoCiclo;
        }

        AtualizarCiclo();
    }

    void AtualizarCiclo()
    {
        float progressoDia = tempoCiclo / duracaoDia;

        bool eDia = tempoCiclo < duracaoDia;

        float progressoNoite =
            (tempoCiclo - duracaoDia) / duracaoNoite;

        float transicao;

        Color corLuz;
        Color corCeu;
        float intensidade;

        if (eDia)
        {
            transicao = Mathf.SmoothStep(
                0f, 1f,
                Mathf.InverseLerp(0.65f, 1f, progressoDia)
            );

            corLuz = Color.Lerp(
                corDia,
                corEntardecer,
                transicao
            );

            corCeu = Color.Lerp(
                ceuDia,
                ceuEntardecer,
                transicao
            );

            intensidade = Mathf.Lerp(
                intensidadeDia,
                intensidadeNoite,
                transicao
            );
        }
        else
        {
            transicao = Mathf.SmoothStep(
                0f, 1f,
                Mathf.InverseLerp(0.65f, 1f, progressoNoite)
            );

            corLuz = Color.Lerp(
                corNoite,
                corAmanhecer,
                transicao
            );

            corCeu = Color.Lerp(
                ceuNoite,
                ceuAmanhecer,
                transicao
            );

            intensidade = Mathf.Lerp(
                intensidadeNoite,
                intensidadeDia,
                transicao
            );
        }

        if (luzGlobal != null)
        {
            luzGlobal.color = corLuz;
            luzGlobal.intensity = intensidade;
        }

        if (cameraPrincipal != null)
        {
            cameraPrincipal.backgroundColor = corCeu;
        }

        AtualizarSol(progressoDia, eDia);
        AtualizarLua(progressoNoite, !eDia);
        AtualizarEstrelas(progressoNoite, !eDia);
    }

    void AtualizarSol(float progresso, bool visivel)
    {
        if (sol == null) return;

        sol.gameObject.SetActive(visivel);

        if (!visivel) return;

        // O sol percorre um arco um pouco maior que 180 graus.
        float angulo = Mathf.Lerp(180f, -15f, progresso);
        float radianos = angulo * Mathf.Deg2Rad;

        Vector3 posicao = CalcularPosicaoCeleste(radianos);

        sol.position = posicao;
    }

    void AtualizarLua(float progresso, bool visivel)
    {
        if (lua == null) return;

        lua.gameObject.SetActive(visivel);

        if (!visivel) return;

        // A lua desce gradualmente até ultrapassar o horizonte.
        float angulo = Mathf.Lerp(180f, -15f, progresso);
        float radianos = angulo * Mathf.Deg2Rad;

        Vector3 posicao = CalcularPosicaoCeleste(radianos);

        lua.position = posicao;
    }

    Vector3 CalcularPosicaoCeleste(float radianos)
    {
        float largura = cameraPrincipal != null
            ? cameraPrincipal.orthographicSize *
              cameraPrincipal.aspect
            : 10f;

        float alcanceHorizontal = largura * 0.85f;

        float x = Mathf.Cos(radianos) * alcanceHorizontal;

        float y = Mathf.Sin(radianos) *
                  alturaTrajetoria;

        Vector3 centro = cameraPrincipal != null
            ? cameraPrincipal.transform.position
            : Vector3.zero;

        return new Vector3(
            centro.x + x,
            centro.y + y,
            0f
        );
    }

    void AtualizarEstrelas(float progresso, bool visivel)
    {
        if (estrelas == null) return;

        float alpha = 0f;

        if (visivel)
        {
            // Surgem gradualmente no início da noite.
            float surgimento = Mathf.SmoothStep(
                0f, 1f,
                Mathf.InverseLerp(0f, 0.15f, progresso)
            );

            // Desaparecem gradualmente no final da noite.
            float desaparecimento = 1f - Mathf.SmoothStep(
                0f, 1f,
                Mathf.InverseLerp(0.85f, 1f, progresso)
            );

            alpha = surgimento * desaparecimento;
        }

        Color cor = estrelas.color;
        cor.a = alpha;
        estrelas.color = cor;
    }
}
