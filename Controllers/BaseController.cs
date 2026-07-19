using Microsoft.AspNetCore.Mvc;

namespace MediTwin.Controllers
{
    public class BaseController : Controller
    {


        protected bool UsuarioLogueado()
        {

            return HttpContext.Session.GetInt32(
                "UsuarioId"
            ) != null;

        }





        protected int UsuarioIdActual()
        {

            return HttpContext.Session.GetInt32(
                "UsuarioId"
            ) ?? 0;

        }






        public override void OnActionExecuting(
            Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {


            var controlador =
                context.RouteData.Values["controller"]
                ?.ToString();



            // Permitir entrar a Cuenta
            // sin estar logueado

            if(controlador != "Cuenta")
            {


                if(!UsuarioLogueado())
                {

                    context.Result =
                        new RedirectToActionResult(
                            "Login",
                            "Cuenta",
                            null
                        );

                }

            }




            base.OnActionExecuting(context);

        }


    }
}