Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# CQRS.MediatR.AutoMapper.App

.NET 9 ile geliþtirilmiþ, ürün iþlemlerini CQRS, MediatR, AutoMapper ve Entity Framework Core kullanarak gerçekleþtiren ASP.NET Core Web API örneðidir.

## Ýçindekiler

- [Projenin amacý](#projenin-amacý)
- [Mimari](#mimari)
- [Kullanýlan teknolojiler ve NuGet paketleri](#kullanýlan-teknolojiler-ve-nuget-paketleri)
- [Proje yapýsý](#proje-yapýsý)
- [Ýstek akýþý](#i?stek-akýþý)
- [API uç noktalarý](#api-uç-noktalarý)
- [Kurulum ve çalýþtýrma](#kurulum-ve-çalýþtýrma)
- [Veri eriþimi](#veri-eriþimi)
- [Swagger](#swagger)
- [Geliþtirme notlarý](#geliþtirme-notlarý)

## Projenin amacý

Bu proje, bir ürün kaydýnýn API katmanýndan veri eriþim katmanýna kadar nasýl ilerlediðini gösteren katmanlý bir uygulama örneðidir. Uygulamada:

- HTTP istekleri `ProductController` tarafýndan alýnýr.
- Ýþlemler MediatR üzerinden ilgili command veya query handler'a yönlendirilir.
- Veritabaný iþlemleri repository soyutlamasý üzerinden gerçekleþtirilir.
- Yeni ürün oluþturma sýrasýnda request modeli AutoMapper ile domain entity'sine dönüþtürülür.
- Entity Framework Core, ürün verilerinin kalýcý veya bellek içi depolama seçenekleriyle yönetilmesini saðlar.

## Mimari

Uygulama aþaðýdaki katmanlardan oluþur:

### API

`CQRS.MediatR.AutoMapper.API`, HTTP giriþ noktasýdýr. `ProductController`, MediatR aracýlýðýyla uygulama katmanýndaki iþlemleri çaðýrýr. Controller doðrudan `DbContext` veya repository kullanmaz.

### Application

`CQRS.MediatR.AutoMapper.Application`, kullaným senaryolarýný içerir. `ProductCreateCommand`, `ProductAllQuery` ve `ProductByIdQuery` gibi request modelleri ile bunlarýn handler sýnýflarý burada bulunur. Bu katman repository interface'lerine baðýmlýdýr.

### Domain

`CQRS.MediatR.AutoMapper.Domain`, uygulamanýn temel iþ modellerini barýndýrýr. `Product` entity'si bu katmanda tanýmlanýr ve altyapý teknolojilerinden baðýmsýzdýr.

### Infrastructure / Persistence

`CQRS.Infrastruc.Persistence`, Entity Framework Core altyapýsýný, `ApplicationDbContext` sýnýfýný ve repository implementasyonlarýný içerir. `ProductRepository`, generic repository'den türeyerek `IProductRepository` sözleþmesini uygular.

## Kullanýlan teknolojiler ve NuGet paketleri

| Paket | Sürüm | Kullanýldýðý proje | Açýklama |
|---|---:|---|---|
| `Microsoft.AspNetCore.OpenApi` | `9.0.15` | API | ASP.NET Core API'si için OpenAPI desteði saðlar. |
| `Swashbuckle.AspNetCore` | `9.0.6` | API | OpenAPI dokümaný ve Swagger UI üretir. |
| `AutoMapper` | `16.3.0` | Application | Command/request modelleri ile domain entity'leri arasýndaki dönüþümleri yönetir. |
| `MediatR` | `14.3.0` | Application | CQRS request'lerini ilgili handler'lara gönderir ve controller-handler baðýmlýlýðýný azaltýr. |
| `Microsoft.EntityFrameworkCore` | `9.0.22` | Persistence | ORM altyapýsýný ve `DbContext` API'sini saðlar. |
| `Microsoft.EntityFrameworkCore.InMemory` | `9.0.22` | Persistence | Geliþtirme ve test senaryolarý için bellek içi veritabaný saðlayýcýsýdýr. |
| `Microsoft.EntityFrameworkCore.SqlServer` | `9.0.22` | Persistence | SQL Server veritabaný saðlayýcýsýdýr. |

## Proje yapýsý

CQRS.MediatR.AutoMapper.App/
??? CQRS.MediatR.AutoMapper.API/
?   ??? Controllers/
?   ?   ??? ProductController.cs
?   ??? Program.cs
??? CQRS.MediatR.AutoMapper.Application/
?   ??? Features/
?   ?   ??? Commands/
?   ?   ?   ??? ProductCreateCommand.cs
?   ?   ??? Queries/
?   ?   ?   ??? ProductAllQuery.cs
?   ?   ?   ??? ProductByIdQuery.cs
?   ?   ??? ...
?   ??? Interfaces/Repositories/
?   ??? CQRS.MediatR.AutoMapper.Application.csproj
??? src/
    ??? Core/CQRS.MediatR.AutoMapper.Domain/
    ?   ??? Models/Entities/Product.cs
    ??? Infrastructure/CQRS.Infrastruc.Persistence/
        ??? Context/ApplicationDbContext.cs
        ??? Repositories/ProductRepository.cs
        ??? CQRS.Infrastruc.Persistence.csproj

## Ýstek akýþý

### Ürün oluþturma

1. Ýstemci `POST /api/Product/add` adresine ürün bilgilerini gönderir.
2. `ProductController`, `ProductCreateCommand` nesnesini oluþturur ve `_mediator.Send` ile MediatR'a iletir.
3. `ProductCreateCommandHandler`, repository ve `IMapper` baðýmlýlýklarýný alýr.
4. `_mapper.Map<Product>(request)` çaðrýsýyla command nesnesi `Product` entity'sine dönüþtürülür.
5. `IProductRepository.AddResultAsync` ile ürün kaydedilir.
6. Oluþturulan ürünün `Guid` deðeri HTTP yanýtýnda döndürülür.

### Tüm ürünleri getirme

1. Ýstemci `GET /api/Product/all` adresine istek gönderir.
2. Controller bir `ProductAllQuery` oluþturur.
3. MediatR, `ProductAllQueryHandler` sýnýfýný çalýþtýrýr.
4. Handler, `IProductRepository.GetAllAsync` metoduyla ürünleri alýr.
5. Ürün listesi `200 OK` yanýtýyla döndürülür.

### Id ile ürün getirme

1. Ýstemci `GET /api/Product/{id}` adresine istek gönderir.
2. Controller, `ProductByIdQuery` nesnesini MediatR'a gönderir.
3. Ýlgili handler repository üzerinden ürünü sorgular.
4. Bulunan ürün `200 OK` yanýtýyla döndürülür.

## API uç noktalarý

| HTTP metodu | Adres | Açýklama | Gövde |
|---|---|---|---|
| `GET` | `/api/Product/all` | Tüm ürünleri getirir. | Yok |
| `POST` | `/api/Product/add` | Yeni ürün ekler. | `ProductCreateCommand` JSON nesnesi |
| `GET` | `/api/Product/{id}` | Belirtilen `Guid` deðerine sahip ürünü getirir. | Yok |

Örnek ürün oluþturma isteði:

{
  "name": "Kablosuz Klavye",
  "price": 1299.90,
  "stock": 25,
  "description": "Bluetooth destekli kablosuz klavye"
}

Örnek istek:

curl -X POST "https://localhost:5001/api/Product/add" \
  -H "Content-Type: application/json" \
  -d '{"name":"Kablosuz Klavye","price":1299.90,"stock":25,"description":"Bluetooth destekli kablosuz klavye"}'

## Kurulum ve çalýþtýrma

### Gereksinimler

- Visual Studio 2022 veya .NET 9 SDK
- HTTPS geliþtirme sertifikasý
- SQL Server kullanýlýyorsa eriþilebilir bir SQL Server instance'ý

### Çalýþtýrma

1. Çözümü Visual Studio 2022 ile açýn.
2. `CQRS.MediatR.AutoMapper.API` projesini baþlangýç projesi olarak seçin.
3. NuGet paketlerini geri yükleyin.
4. `Ctrl+F5` veya `F5` ile uygulamayý çalýþtýrýn.
5. Geliþtirme ortamýnda Swagger arayüzünü `/swagger` adresinden açýn.

Komut satýrýndan çalýþtýrmak için:

dotnet restore
dotnet run --project CQRS.MediatR.AutoMapper.API/CQRS.MediatR.AutoMapper.API.csproj

## Veri eriþimi

`ApplicationDbContext`, `Products` adlý `DbSet<Product>` tanýmý üzerinden ürün tablosuna eriþim saðlar. Repository katmaný, veri eriþim ayrýntýlarýný Application katmanýndan gizler.

Persistence projesinde hem `Microsoft.EntityFrameworkCore.InMemory` hem de `Microsoft.EntityFrameworkCore.SqlServer` paketleri bulunduðundan, uygulama yapýlandýrmasýna göre geliþtirme/test için bellek içi saðlayýcý veya gerçek ortam için SQL Server kullanýlabilir. Etkin saðlayýcý ve baðlantý dizesi, uygulamanýn servis kayýtlarý ile yapýlandýrma dosyalarý kontrol edilerek belirlenmelidir.

## Swagger

`Program.cs` içinde `AddSwaggerGen` ile Swagger servisleri eklenir. Uygulama geliþtirme ortamýnda çalýþýrken `UseSwagger` ve `UseSwaggerUI` etkinleþtirilir. Swagger UI adresi:

https://localhost:<port>/swagger


Swagger yalnýzca `Development` ortamýnda etkinleþtirildiði için baþka ortamlarda görünmemesi beklenen davranýþtýr.

## Geliþtirme notlarý

- Command ve query sýnýflarý tek bir kullaným senaryosunu temsil eder; yeni iþlemler ayný CQRS düzeni izlenerek eklenebilir.
- Controller içinde doðrudan veri eriþimi yapýlmamasý, katmanlar arasýndaki baðýmlýlýðý sýnýrlar.
- AutoMapper profilleri geniþletilerek yeni entity ve DTO dönüþümleri merkezi biçimde tanýmlanabilir.
- Üretim ortamýnda baðlantý dizeleri güvenli yapýlandýrma/secret yönetimiyle saklanmalýdýr.
- API doðrulamasý, standart hata yanýtlarý, yetkilendirme ve global exception handling gibi konular üretim kullanýmý öncesinde eklenmelidir.
- Paket sürümleri proje dosyalarýndaki deðerlerle eþleþtirilmelidir; EF Core saðlayýcýlarýnýn ayný ana/minör sürüm çizgisinde tutulmasý önerilir.

This revised README maintains the original structure while enhancing clarity and coherence, ensuring that all necessary information is presented in a logical flow.