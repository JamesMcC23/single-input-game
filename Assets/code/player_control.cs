using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.U2D;
using Unity.VisualScripting;

public class player_control : MonoBehaviour
{
    [SerializeField] private Image cursor_image;
    
    private Vector2 mouse_position;
    private Vector2 current_mouse_position;
    [SerializeField] private float seconds_delay = 0.1f;
    bool enumerator_switch;
    [SerializeField] float rotate_speed;
    [SerializeField] float move_speed;
    [SerializeField] Texture2D cursor_sprites;
    private Rigidbody player_body;
    private Vector3 start_point;
    private bool can_move = true;
    [SerializeField] float check_distance;
    [SerializeField] float check_radius = 0.5f;



    
    void Awake()
    {
        enumerator_switch = true;
        cursor_sprites = Resources.Load<Texture2D>("Assets/assets/directional arrows.png");
        player_body = GetComponent<Rigidbody>();
        start_point = player_body.transform.position;
    }


    void Update()
    {
        //movement variables
        mouse_position = Mouse.current.position.ReadValue();
        cursor_image.transform.position = mouse_position;
        float rotate_parameter = (Screen.width / 2);
        float x_difference;
        float y_difference;

        //interaction variables
        Camera player_camera = GetComponentInChildren<Camera>();
        Physics.SphereCast(transform.rotation * player_body.transform.position + new Vector3(0,0,check_distance),check_radius,Vector3.forward,out RaycastHit hit,check_radius);
        
        
        if(hit.collider != null)
        {
            if(!hit.collider.gameObject.CompareTag("floor"))
            {
                can_move = false;
            }
            else
            {
                can_move = true;
            }  
        }
        else
        {
            can_move = true;
        }
        
        
        // movement scripting 
        if(mouse_position.y <= (Screen.height / 2))
        {
            
            
            if(mouse_position.x <= (Screen.width / 2))
            {
                //left hand side
                
                y_difference = current_mouse_position.y - mouse_position.y;
                /*Physics.SphereCastAll(player_body.transform.position + new Vector3(0,0,check_distance),wall_check_radius,Vector3.forward,wall_check_radius,out RaycastHit hit);
                if(!hit.collider.gameObject.CompareTag("floor"))
                {
                    
                }
                */
                if(y_difference > 0)
                {
                    if(can_move)
                    {
                        transform.Translate(new Vector3(0,0,move_speed * (y_difference/(Screen.height / 2))));
                }
                    }
                   
       
            }
            else if(mouse_position.x >= (Screen.width / 2))
            {
                //right hand side
                // cursor_image.sprite = Resources.Load("Assets/assets/directional arrows.png");
                x_difference = current_mouse_position.x - mouse_position.x;
                this.transform.localEulerAngles += new Vector3(0,rotate_speed * (x_difference/(Screen.width / 2)),0);

            }
            else
            {
                //cursor_image.sprite = ;
            }

            Debug.Log(can_move);
        }

        if(enumerator_switch == true)
        {
            enumerator_switch = false;
            StartCoroutine(mouse_position_per_frames());
        }

        //interaction scripting
        


    }

    IEnumerator mouse_position_per_frames()
    {
        current_mouse_position = mouse_position;
        yield return new WaitForSeconds(seconds_delay);
        enumerator_switch = true;
    }

    void OnDrawGizmos()
    {
        Rigidbody player_body;
        player_body = GetComponent<Rigidbody>();
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.rotation * player_body.transform.position + new Vector3(0,0,check_distance),check_radius);
    }



}
