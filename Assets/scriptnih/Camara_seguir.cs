using UnityEngine;

public class Camara_seguir : MonoBehaviour
{
	public Transform jugador;
	public float speed = 5.0f;
	public float limiteInicioX = 0f;
	public Transform cameraStart;
	
	//efecto parallax
	
	public Transform[] fondos; 
	public float [] velocidadParallax;
	
	private Vector3 posAnteriorCamara;
	
	void Start () {
		posAnteriorCamara = transform.position;	
		if (cameraStart != null)
			limiteInicioX = cameraStart.position.x;
		else
			limiteInicioX = jugador.position.x;
	}
	
	void Update()
	{
		float x = Mathf.Max(jugador.position.x, limiteInicioX);
		Vector3 destino = new Vector3(x, jugador.position.y, transform.position.z);
		transform.position = Vector3.Lerp (transform.position, destino, speed*Time.deltaTime);  
		Debug.Log("limiteInicioX: " + limiteInicioX + " jugadorX: " + jugador.position.x);
	
	
		Vector3 deltaCamara = transform.position - posAnteriorCamara;
		Debug.Log("Fondos: " + fondos.Length + " | Velocidades: " + velocidadParallax.Length);
			for(int i = 0; i < fondos.Length; i++)		{
			float factor = velocidadParallax[i];
			fondos [i].position += new	Vector3(deltaCamara.x * factor, deltaCamara.y * factor, 0);
		}
		posAnteriorCamara = transform.position;
		
	
	}
}
