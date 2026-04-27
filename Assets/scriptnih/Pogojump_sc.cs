using UnityEngine;

public class Pogojump_sc : MonoBehaviour
{
	
	public Movimiento player;
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
      
        
    }

    // Update is called once per frame
    void Update()
    {
	  
        
        
    }
    
	void OnTriggerEnter2D(Collider2D other)
	{
		if (!gameObject.activeSelf) return;

	
		if ((other.CompareTag("Enemy") || other.CompareTag("Ground")) &&
			player.GetComponent<Rigidbody2D>().linearVelocity.y <= 0)
		{
			player.Rebote();
		}
	}
     
}
