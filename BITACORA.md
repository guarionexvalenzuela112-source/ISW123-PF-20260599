## 2026-12-04 · 4 h 26 min
- Hice: diseñe el modelo (Miembro, MiembroRegular, MiembroPremium, planes y precios)
- , cree el repositorio y el proyecto, y escribi el README
- 
- Problema:hoy tuve un problema con el repositorio, El repositorio local quedó separado del de GitHub y
- , además, el nombre del repositorio no coincidía con el que pide el enunciado.
- 
- Cómo lo resolví: borre la carpeta local y el repositorio y lo cree nuva vez con el nombre correcto, y luego subí el proyecto a GitHub.
- Commit: : "Proyecto Windows Forms inicial"

## 2026-12-05 · 1 h 30 min
- Hice: cree la clase MiembroRegular y  la clase miembroRegular y su método CalcularTotal
- 
- Problema: en cada clase tenia que calcular lo mismo y si luego se agregan un nuevo tipo de plan,
- tendría que realizar todo el codigo, lo cual no es eficiente.
- 
- Cómo lo resolví: creando el metodo CalcularTotal donde cada clase hereda ese metodo
- y solo hay que definir el precio de la mensualidad como constante asi cada clase calcula en base al precio de su mensualidad
- 
- Commit: creacion de la clase miembroPRIMIUM y de miembroRegular tambien cree el metodo calcularTotal

## 2026-12-09 . 2 h 15 min
- Hice: Agregué FechaVencimiento y EstaVencida a Miembro.
Creé la interfaz IVencible y la apliqué a Miembro.
Implementé IComparable para ordenar miembros por vencimiento.
Creé RegistroMiembros, que guarda miembros y se puede recorrer con foreach (IEnumerable).
Creé la excepción propia SuscripcionVencidaException y el método RegistrarEntrada, que la lanza.
Agregué el evento EntradaRechazada.

- Problema:La propiedad Plan quedó duplicada en Miembro.
- 
- Cómo lo resolví: Borre la copia del final y deje la de arriba. El contador volvió a 0.
- Commit: Agrego vencimiento y EstaVencida a Miembro
Agrego la interfaz IVencible
Agrego IComparable a Miembro
Agrego RegistroMiembros con IEnumerable
Agrego SuscripcionVencidaException
Agrego RegistrarEntrada que lanza SuscripcionVencidaException
Agrego el evento EntradaRechazada

## 2026-12-10 · 2h 3min 
- Hice:Terminé RegistroAvisos, el primer suscriptor del evento EntradaRechazada.
Creé el record Pago.
Creé el Repositorio<T> genérico, con un método para filtrar mediante una expresión lambda, y lo probé con pagos desde el formulario.
Creé el atributo ColumnaAttribute y empecé a marcar las propiedades de Miembro con [Columna(...)].

- Problema: Al crear ColumnaAttribute, escribí [AttributeUsage(AttributeTargets.Property)] encima de la propiedad Titulo, dentro de la clase.
- 
- Cómo lo resolví: Al crear ColumnaAttribute, escribí [AttributeUsage(AttributeTargets.Property)] encima de la propiedad Titulo, dentro de la clase.
- 
- Commit: Agrego RegistroAvisos como suscriptor del evento
Agrego el record Pago
Agrego Repositorio genérico con filtro por lambda
Agrego el atributo Columna
Marco las propiedades de Miembro con [Columna]

## 2026-12-11 · 3h 30min
- Hice: creé la clase Reportes, que lee con reflection las propiedades marcadas con [Columna] y arma el reporte
- con StringBuilder en formato es-DO. Agregué BuscarPorNombre sin importar mayúsculas, el ProcesadorCuotas asíncrono con progreso y cancelación,
- y armé el formulario: agregar miembros con try/catch, registrar entrada con el evento y sus dos suscriptores, y mostrar la lista.
- 
- Problema: al renombrar la clase del formulario, quedó llamada lblAviso en lugar de Form1, y el compilador marcó errores
- porque la clase y la etiqueta tenían el mismo nombre. También el diseñador dejó de abrir porque Form1.
- Designer.cs seguía conectado a un método label6_Click que ya no existía.
- 
- Cómo lo resolví: devolví el nombre Form1 a la clase y al constructor, y borré en Form1.Designer.cs la línea que conectaba label6_Click.
- Aprendí a no hacer doble clic en las etiquetas ni borrar a mano métodos que el diseñador usa.
- 
- Commit: - Commit: "Agrego Reportes con reflection, Agrego BuscarPorNombre al registro", "Agrego ProcesadorCuotas",
- "Agrego el formulario para agregar", "Agrego busqueda y reporte al formulario"

## 2026-12-12 · <5h 20 min>
- Hice: conecté el registro de entrada con el evento EntradaRechazada y sus dos suscriptores (RegistroAvisos y el aviso en pantalla).
- Agregué el cálculo de cuotas asíncrono con barra de progreso y botón de cancelar, el registro de pagos con el record Pago
- y el Repositorio genérico filtrado con una lambda, y conecté la búsqueda por nombre. También completé el README con las reglas, los precios
- y la forma de usarlo.
- 
- Problema: al probar el botón de registrar pago, la etiqueta seguía diciendo "Pagos" aunque el código estaba bien. 
- Estaba ejecutando una versión vieja del programa, abierta antes de agregar la etiqueta nueva, y además tenía dos etiquetas de pagos duplicadas.
- 
- Cómo lo resolví: borré las etiquetas repetidas, creé una sola llamada lblPagos, cerré el programa, recompilé la solución y lo ejecuté de nuevo.
- Aprendí que cambiar el código no actualiza una ventana que ya está corriendo, y que hay que detenerla antes de probar.
- 
- Commit:- Commit: "Agrego calculo de cuotas asincrono con progreso y cancelacion", "Agrego conteo por plan con Dictionary",
- "Agrego registro de pagos con Repositorio generico y lambda"