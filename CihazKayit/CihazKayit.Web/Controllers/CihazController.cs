using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.Linq;
using CihazKayit.Web.Models.Domain;
using CihazKayit.Web.Models.ViewModels;
using CihazKayit.Web.Repositories;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class CihazController : Controller
{
    private readonly IHastaneRepository _hastaneRepository;
    private readonly ICihazRepository _cihazRepository;

    public CihazController(IHastaneRepository hastaneRepository, ICihazRepository cihazRepository)
    {
        _hastaneRepository = hastaneRepository;
        _cihazRepository = cihazRepository;
    }

    [HttpGet]
    public async Task<IActionResult> KayitEkrani(int? id)
    {
        var viewModel = new CihazKayitViewModel();
        viewModel.FormModel = new CihazKayitFormModel();

        if (id.HasValue && id.Value > 0)
        {
            var cihaz = await _cihazRepository.GetByIdAsync(id.Value);
            if (cihaz != null)
            {
                viewModel.FormModel.Id = cihaz.Id;
                viewModel.FormModel.HastaneId = cihaz.HastaneId;
                viewModel.FormModel.CihazMarkaModel = cihaz.CihazMarkaModel;
                viewModel.FormModel.CihazAdetBilgisi = cihaz.CihazAdetBilgisi;
                viewModel.FormModel.AyniLokasyonFarklıZamanCihazAdedi = cihaz.AyniLokasyonFarklıZamanCihazAdedi;
                viewModel.FormModel.AyniLokasyonCihazAdedi = cihaz.AyniLokasyonCihazAdedi;
                viewModel.FormModel.FarkliLokasyonCihazAdedi = cihaz.FarkliLokasyonCihazAdedi;
                viewModel.FormModel.CihazId = cihaz.CihazId;
                viewModel.FormModel.Konum = cihaz.Konum;
            }
        }

        var hastaneler = await _hastaneRepository.GetAllAsync();
        viewModel.Hastaneler = hastaneler.Select(h => new SelectListItem
        {
            Value = h.Id.ToString(),
            Text = h.HastaneAdi
        }).ToList();

        var cihazlar = await _cihazRepository.GetAllAsync();
        viewModel.CihazAdlari = cihazlar.Select(h => new SelectListItem
        {
            Value = h.Id.ToString(),
            Text = h.CihazAdi
        }).ToList();

        return View(viewModel);
    }

    [HttpGet]
    public async Task<JsonResult> GetCihazlar()
    {
        var cihazlar = await _cihazRepository.GetAllForGridAsync();

        return Json(cihazlar);
    }

    [HttpDelete]
    [Route("Cihaz/DeleteCihaz/{id}")]
    public async Task<IActionResult> DeleteCihaz(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Geçersiz Id.");
        }

        var isDeleted = await _cihazRepository.DeleteAsync(id);

        if (isDeleted)
        {
            return Ok();
        }
        else
        {
            return BadRequest("Cihaz silinirken bir hata oluştu.");
        }
    }

    [HttpPost]
    public async Task<IActionResult> KayitEkrani(CihazKayitViewModel viewModel)
    {
        if (!ModelState.IsValid) {
            var hastaneler = await _hastaneRepository.GetAllAsync();
         viewModel.Hastaneler = hastaneler.Select(h => new SelectListItem
        {
            Value = h.Id.ToString(),
            Text = h.HastaneAdi
        }).ToList();
            var cihazlar = await _cihazRepository.GetAllAsync();
            viewModel.CihazAdlari = cihazlar.Select(h => new SelectListItem
            {
                Value = h.Id.ToString(),
                Text = h.CihazAdi
            }).ToList();
            return View(viewModel);
        }

            var cihazData = new Cihaz
             {
            Id = viewModel.FormModel.Id,
            HastaneId = viewModel.FormModel.HastaneId,
            CihazId = viewModel.FormModel.CihazId,
            CihazMarkaModel = viewModel.FormModel.CihazMarkaModel,
            CihazAdetBilgisi = viewModel.FormModel.CihazAdetBilgisi,
            Konum = viewModel.FormModel.Konum,
            AyniLokasyonCihazAdedi = viewModel.FormModel.AyniLokasyonCihazAdedi,
            FarkliLokasyonCihazAdedi = viewModel.FormModel.FarkliLokasyonCihazAdedi,
            AyniLokasyonFarklıZamanCihazAdedi = viewModel.FormModel.AyniLokasyonFarklıZamanCihazAdedi

             };
       
        try
        {
            if (cihazData.Id > 0)
            {
                await _cihazRepository.UpdateAsync(cihazData);
            }
            else
            {
                await _cihazRepository.AddAsync(cihazData);
            }

            var script = @"
        <script>
            if (window.parent && window.parent.closePopupAndRefresh) {
                window.parent.closePopupAndRefresh();
            } else {
                window.parent.location.reload();
            }
        </script>";

            return Content(script, "text/html");
        }
        catch (Exception ex)
        {
            ViewBag.ErrorMessage = "İşlem sırasında bir hata oluştu: " + ex.Message;
            return View(viewModel);
        }
    }
}