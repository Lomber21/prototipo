using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;


public class Movimiento : MonoBehaviour
{
    public float velocidad = 1.0f;
    public float JumpS = 0.5f;
    private Rigidbody2D rb;
    private bool enSuelo = true;
	private SpriteRenderer spriteRenderer;
	public int contadorMonedas;
	public int vidas = 3;
	
	
	public Sprite barra0;
	public Sprite barra1;
	public Sprite barra2;
	public Sprite barra3;
	public Image barraVida;	
	
	
	public TMP_Text textoPuntos;
	
	public float tiempodmg =0.5f;
	public float intervaloppd =0.1f;
	public float fuerzaempujeX =4f;
	public float fuerzaempujeY =3f;
	
	private bool recibiendodano = false;
	private Color colrOriginal;
	private Animator animator;
	private bool bastonpuesto = false;
	private float anguloActual = 0f;
	private bool haciendoPogo = false;
	private bool cargandoBaston = false;
	private bool enCatapulta = false;
	
	
	public GameObject hitbox;
	public GameObject hitbox_catapulta;

	public float fuerzaSaltoBaston = 10f;
	public float anguloMax = 60f;
	public float velocidadCarga = 100f;


	public float tiempoHitbox = 0.15f;
	public float fuerzaPogo = 8f;
	public float multiplicadorPogo = 1.5f;
	public float reboteMin = 6f;
	public float reboteMax = 15f;


	public Transform baston;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
	    spriteRenderer = GetComponent<SpriteRenderer>();
	    colrOriginal = spriteRenderer.color;
	    
	    animator = GetComponent <Animator> ();
	    
	    ActualizarVidaUI();

	    barraVida.enabled = true;  
	    
    }
    
    

    // Update is called once per frame
    void Update()
    {

	    if (Input.GetKeyDown(KeyCode.X) && enSuelo)
	    {
		    bastonpuesto = true;
		    cargandoBaston = true;
		    anguloActual = 0f;
		    rb.linearVelocity= Vector2.zero;
	    }
	    
	    if (bastonpuesto)
	    {
		    float input = Input.GetAxis ("Horizontal");
		    anguloActual += input * velocidadCarga * Time.deltaTime;
		    
		    anguloActual = Mathf.Clamp (anguloActual, -anguloMax, anguloMax);	
		    float direccion = spriteRenderer.flipX ? -1f : 1f;
		    baston.localRotation = Quaternion.Euler(0f, 0f, anguloActual * direccion);

		    float porcentaje = Mathf.Abs(anguloActual) / anguloMax;

		    int nivel = 0;

		    if (porcentaje > 0.75f)
			    nivel = 3;
		    else if (porcentaje > 0.5f)
			    nivel = 2;
		    else if (porcentaje > 0.25f)
			    nivel = 1;
		    else
			    nivel = 0;

		    animator.SetInteger("nivelBaston", nivel);

		    if (nivel == 0)
			    animator.Play("baston_0");
		    else if (nivel == 1)
			    animator.Play("baston_1");
		    else if (nivel == 2)
			    animator.Play("baston_2");
		    else if (nivel == 3)
			    animator.Play("baston_3");


	    }
	    if (Input.GetKeyUp(KeyCode.X) && bastonpuesto)
	    {
		    LanzarBaston();
		    bastonpuesto = false;
		    cargandoBaston = false;
		    enCatapulta = true;
		    baston.localRotation = Quaternion.identity;
	    }








	    if (Input.GetKeyDown(KeyCode.Z))
	    {
		    StartCoroutine(ActivarHitbox());
		    haciendoPogo = true;
		    animator.Play("pogo");
	    }
	    


	    
	    
	    

        float movimientoX = Input.GetAxis("Horizontal");
	    
	    if (enCatapulta)
	    {
		    spriteRenderer.flipX = rb.linearVelocity.x < 0;
	    }
	    
	    if (!enCatapulta){
	    if (movimientoX > 0)
		    spriteRenderer.flipX = true;


	    else if (movimientoX < 0)
		    spriteRenderer.flipX = false;	    
	    }
	    
	    if (!bastonpuesto)
	    {       
	    transform.Translate(movimientoX * velocidad * Time.deltaTime, 0f, 0f);
		

        if (movimientoX > 0)
        {
            spriteRenderer.flipX = false;


        }
        if (movimientoX < 0)
        {
            spriteRenderer.flipX = true;

        }

        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpS);
            enSuelo = false;

        }
		    if (!haciendoPogo && !cargandoBaston)
		    {
			    if (enCatapulta)
		 {
    		 if (!animator.GetCurrentAnimatorStateInfo(0).IsName("catapulta_air"))
	        animator.Play("catapulta_air");
		 }
		    	
			    else if (!enSuelo)
			    {
        if (rb.linearVelocity.y > 0)
        {
	        animator.Play("jump");
        }
        else if (rb.linearVelocity.y < 0)
        {
	        animator.Play("fall");
        }
			    }
			    else if (movimientoX != 0)
			    {
        animator.Play("walk");
			    }
			    else
			    {
        animator.Play("idle");
			    }
		    }
	    }
    }
    
    
	void ActualizarVidaUI()
	{
		
			if (vidas == 3)
			
				
				barraVida.sprite = barra3;
			
			
			else if (vidas == 2)
				barraVida.sprite = barra2;
		
			
			else if (vidas == 1)
				barraVida.sprite = barra1;
			
			
			else
				barraVida.sprite = barra0;
		}
	
    
    
    
    
    
    
    
    
    void OnTriggerEnter2D(Collider2D other)
    {
        
	    if (other.CompareTag  ("moneda"))
        {
		   
	        contadorMonedas = contadorMonedas +1;
		    textoPuntos.text = "Monedas: " + contadorMonedas;       
		    
	        Destroy (other.gameObject);
        }
	  
	    if (other.CompareTag("pinchos") && vidas > 0)
	    {
		    Rigidbody2D rb = GetComponent<Rigidbody2D>();

		    if (rb.linearVelocity.y <= 0f)
		    {
			    vidas--;

			    ActualizarVidaUI();

			   

			    RecibirDano();

			    if (vidas <= 0)
			    {
				    Debug.Log("Game over");
				    Invoke("reiniciarNivel", 0.5f);
			    }
		    }
	    }
	    
	    
        
    }
    
	void RecibirDano()
	{
		recibiendodano = true;
		spriteRenderer.color = Color.red;
		float direccionEmpuje = spriteRenderer.flipX ? 1f : -1f;
		rb.linearVelocity = new Vector2 (direccionEmpuje * fuerzaempujeX, fuerzaempujeY);
		Invoke ("VolverNormal",tiempodmg);
		
	}
    
	void VolverNormal ()
	{
		recibiendodano = false;	
		spriteRenderer.color = colrOriginal;
	}
    
	void reiniciarNivel ()
	{
		Scene escenaActual = SceneManager.GetActiveScene();
		SceneManager.LoadScene(escenaActual.name);
		
	}
    
    
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
          
            enSuelo = true;
	        

        }
       
    }
    
	void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Ground"))
		{
			enCatapulta = false;
		}
	}
    
    
    
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
          
            enSuelo = false;
        }
	    
    }
    
	IEnumerator ActivarHitbox()
	{
		hitbox.SetActive(true);
		yield return new WaitForSeconds(tiempoHitbox);
		hitbox.SetActive(false);

		haciendoPogo = false;
	}

	public void Rebote()
	{
		float velocidadCaida = Mathf.Abs(rb.linearVelocity.y);

		float fuerzaFinal = velocidadCaida * multiplicadorPogo;
		fuerzaFinal = Mathf.Clamp(fuerzaFinal, reboteMin, reboteMax);

		rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaFinal);
	}
	
	void LanzarBaston()
	{
		float radianes = anguloActual * Mathf.Deg2Rad;

	
		float potencia = Mathf.Abs(anguloActual) / anguloMax;

		float fuerzaFinal = fuerzaSaltoBaston * potencia;
		
		float direccion = spriteRenderer.flipX ? -1f : 1f;		
	
		

		float fuerzaX = -Mathf.Sin(radianes) * fuerzaFinal;
		float fuerzaY = Mathf.Cos(radianes) * fuerzaFinal;

		rb.linearVelocity = new Vector2(fuerzaX, fuerzaY);
	}


}
      
        
        