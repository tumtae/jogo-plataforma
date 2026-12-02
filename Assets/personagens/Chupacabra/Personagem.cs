 using UnityEngine;
 using UnityEngine.InputSystem;
 public class PersonagemController : MonoBehaviour
 {
 [SerializeField] private Animator animator;
 [SerializeField] private InputAction ataque;
 [SerializeField] private InputAction andar;
 [SerializeField] private InputAction ré;
 private void Start()
 {
 ataque.Enable();
 ataque.performed += Atacar;
 ataque.canceled += SoltouAtaque;

 andar.Enable();
 andar.performed += Andando;
 andar.canceled += ParouAndar;

 ré.Enable();
 ré.performed += Voltando;
 ré.canceled += ParouVoltar;
 }
 private void SoltouAtaque(InputAction.CallbackContext context)
 {
 Debug.Log("Soltou a tecla");
 }
 private void OnDestroy()
 {
 ataque.performed -= Atacar;
 ataque.canceled -= SoltouAtaque;
 }
 

 public void Atacar(InputAction.CallbackContext context)
 {
 animator.SetTrigger("PunchTrigger");
 }

 private void Andando(InputAction.CallbackContext context){
animator.SetBool("Walk Forward", true);
 }

 private void ParouAndar(InputAction.CallbackContext context){
    animator.SetBool("Walk Forward", false);
 }

 private void Voltando(InputAction.CallbackContext context){
    animator.SetBool("Walk Backward", true);
 }
 private void ParouVoltar(InputAction.CallbackContext context){
    animator.SetBool("Walk Backward", false);
 }
 }