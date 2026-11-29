<#import "template.ftl" as layout>
<@layout.registrationLayout displayMessage=false displayInfo=false; section>
  <#if section = "header">
    Error de acceso
  <#elseif section = "form">
    <div id="kc-error-message" class="novatech-intro" role="alert">
      <p>${kcSanitize(message.summary)?no_esc}</p>
      <#if client?? && client.baseUrl?has_content>
        <p><a id="backToApplication" href="${client.baseUrl}">Volver a la aplicación</a></p>
      </#if>
    </div>
  </#if>
</@layout.registrationLayout>
