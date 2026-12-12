# ISW123-PF-20260599 - programa gimnasio

un gimnasio que lleva las suscripciones a mano puede verse´en situaciones complicadas
a la hora de gestionar (vencimientos, cobros, descuentos) por eso se ha creado este programa
que permite llevar un control de los socios y sus pagos de manera sencilla y rápida.

## Reglas del negocio:

La edad del miembro debe estar entre 12 y 80 años.

La fecha de inscripción no puede ser futura (hoy sí se permite).

El plan trimestral tiene 5% de descuento, para regular y premium.

El plan anual tiene 10% de descuento, para regular y premium.

El miembro regular tiene entrenador solo durante el primer mes desde su inscripción,
el entrenador dura hasta el día en que se cumple el mes .

El miembro premium tiene entrenador 5 días a la semana y 2 clases por semana (8 al mes) mientras mantenga la suscripción.

El nombre del miembro no puede estar vacío.

La suscripción vence al sumar a la fecha de inscripción los meses del plan (1, 3 o 12). 
El día del vencimiento todavía vale; está vencida desde el día siguiente.

Un miembro con la suscripción vencida no puede entrar: se rechaza con un aviso y una excepción propia.

## precios 
   
Plan.	

Mensual:

Regular:  RD$1,500 _______
Premium:  RD$3,200

Trimestral (5% de descuento):	

Regular:  RD$4,275________
Premium:  RD$9,120 

Anual (10% de descuento)		

Regular: RD$16,200_________
Premium: RD$34,560

## Como usar el programa:

1. Al abrir el programa, se llenan los datos del miembro: nombre, edad, fecha de inscripción, plan (mensual, trimestral o anual)
1. y tipo (regular o premium). Luego se pulsa **Agregar** y el miembro aparece en la lista con su fecha de vencimiento.
1. Si algún dato es inválido, sale un mensaje de error y el programa sigue funcionando.
2. Para registrar la entrada de un miembro, se selecciona en la lista y se pulsa **Registrar entrada**.
1. Si su suscripción está vencida, se rechaza y aparece un aviso en pantalla.
3. Para cobrar, se selecciona el miembro y se pulsa **Registrar pago**, que guarda el pago con la cuota de su plan.
1. El botón **Calcular cuotas** suma las cuotas de todos los miembros con una barra de progreso y se puede detener con **Cancelar**.
4. El cuadro de búsqueda filtra la lista por nombre sin importar mayúsculas, y el botón **Reporte** muestra los miembros en una tabla
1. con formato dominicano.
