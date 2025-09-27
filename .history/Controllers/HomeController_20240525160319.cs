public async Task<IActionResult> DuyuruDetay(int? id)
    {
        //Id alanı gelmez ise
        if (!id.HasValue)
        {
            return View("Views\\Shared\\_hata.cshtml", "Id alanı gereklidir!");
        }

        var duyuru = await _context.Duyurular.FindAsync(id.Value);
        //verilen id'e göre duyuru yok ise
        if (duyuru == null)
        {
            return View("Views\\Shared\\_hata.cshtml", "İlgili  duyuru bulunamadı!");
        }
        //buraya geldiyse duyuru bulundu ve duyuru view e gönderiliyor
        return View(duyuru);
    }