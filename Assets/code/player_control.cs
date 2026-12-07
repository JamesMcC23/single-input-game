using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.U2D;
using Unity.VisualScripting;

public class player_control : MonoBehaviour
{
    [SerializeField] private GameObject cursor_image;
    
    private Vector2 mouse_position;
    private Vector2 current_mouse_position;
    [SerializeField] private float seconds_delay = 0.1f;
    bool enumerator_switch;
    [SerializeField] float rotate_speed;
    [SerializeField] float move_speed;
    [SerializeField] private Sprite[] cursor_sprites;
    private Rigidbody player_body;
    private Vector3 start_point;
    private bool can_move = true;
    [SerializeField] float check_distance;
    [SerializeField] float check_radius = 0.5f;
    [SerializeField] float velocity_cap = 10;



    
    void Awake()
    {
        //Cursor.visable = false;
        enumerator_switch = true;
        player_body = GetComponent<Rigidbody>();
        start_point = player_body.transform.position;
    }


    void FixedUpdate()
    {
        //movement variables
        mouse_position = Mouse.current.position.ReadValue();
        cursor_image.transform.position = mouse_position;
        float rotate_parameter = (Screen.width / 2);
        float x_difference;
        float y_difference;

        //interaction variables
        Camera player_camera = GetComponentInChildren<Camera>();
        Physics.SphereCast(player_body.transform.position,check_radius,Vector3.forward,out RaycastHit hit,check_radius);
        
        /*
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
        */
        
        
        // movement scripting 
        if(mouse_position.y <= (Screen.height / 2))
        {
            
            
            if(mouse_position.x <= (Screen.width / 2))
            {
                //left hand side
                
                y_difference = current_mouse_position.y - mouse_position.y;
                cursor_image.GetComponent<Image>().sprite = cursor_sprites[1];
                
                if(y_difference > 0)
                {
                    if(can_move)
                    {
                        //transform.Translate(new Vector3(0,0,move_speed * (y_difference/(Screen.height / 2))));
                        //transform.position = Vector3.MoveTowards(transform.position,transform.position + (transform.rotation * Vector3.forward * move_speed * (y_difference/(Screen.height / 2))),10000);
                        player_body.AddForce(Vector3.ClampMagnitude(transform.rotation * Vector3.forward * move_speed * (y_difference/(Screen.height / 2)),velocity_cap));
                    }
                }
                   
       
            }
            else if(mouse_position.x >= (Screen.width / 2))
            {
                //right hand side
                cursor_image.GetComponent<Image>().sprite = cursor_sprites[0];
                x_difference = current_mouse_position.x - mouse_position.x;
                this.transform.localEulerAngles += new Vector3(0,rotate_speed * (x_difference/(Screen.width / 2)),0);

            }
            else
            {
                
            }
            

            Debug.Log(can_move);
        }
        else
        {
            cursor_image.GetComponent<Image>().sprite = cursor_sprites[2];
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
        Rigidbody player_rb;
        player_rb = GetComponent<Rigidbody>();
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(player_rb.transform.position,check_radius);
    }
}
