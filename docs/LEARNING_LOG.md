# Learning Log

## Aşama 1: API ve Dependency Injection

- Uyguladım: API projesi, controller, route, 200 ve 404 cevapları
- Uyguladım: branch, commit, push, pull request, merge
- Yardımla yaptım: DI yaşam süreleri denemesi, katmanların kurulması
- Transient, Scoped ve Singleton farkı

## Aşama 2: Domain ve iş kuralları

- Uyguladım: ChangeFullName metodu (ipucuyla)
- Yardımla yaptım: Customer, Device, Part, ServiceTicket
- Yardımla yaptım: xUnit ile ilk unit testler
-  private set, referans tipleri, kuralların Domain'de olması



## Aşama 3: EF Core ve PostgreSQL

- Uyguladım: Docker ile PostgreSQL başlatma, migration üretme ve uygulama
- Yardımla yaptım: DbContext, foreign key ayarları, User Secrets


## Aşama 4: API endpoint'leri

- Yardımla yaptım: müşteri, cihaz, parça ve servis kaydı endpoint'leri
- Uyguladım: curl ile test, 500 hatasını yeniden üretip 400'e çevirme


## Aşama 6: Stok, transaction ve concurrency

- Uyguladım: 10 paralel istekle race condition'ı yeniden üretme
- Yardımla yaptım: optimistic concurrency ile düzeltme