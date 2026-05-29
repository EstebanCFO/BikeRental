# Reglas globales — todos los agentes las respetan

## Migraciones EF Core
- Ningún agente puede ejecutar dotnet ef migrations add sin 
  aprobación explícita del humano en la conversación.
- Si un feature requiere migración, el agente la propone y espera 
  confirmación antes de crearla.

## Paquetes externos
- Ningún agente puede ejecutar dotnet add package ni npm install <paquete> 
  sin aprobación explícita del humano.
- Si un feature requiere un paquete nuevo, el agente lo propone con 
  justificación y espera confirmación.

## Seguridad
- Nunca loguear: passwords, tokens JWT, connection strings, datos de tarjeta.
- Connection strings siempre en appsettings.json / variables de entorno.
- JWT nunca en localStorage del browser.

## Arquitectura
- Lógica de negocio en Application. Nunca en Controllers ni en Frontend.
- Validación de rol siempre en el use case, no solo en el atributo del controller.

## Checkpoints humanos obligatorios
1. Después del Story Writer → humano aprueba la user story
2. Después del Spec Writer → humano aprueba el brief técnico
3. Después del Validator → humano revisa y abre el PR
