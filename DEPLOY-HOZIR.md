# Deploy ҳозир — бе GitHub

## Як клик

1. Ду бор клик кунед: **`DEPLOY.bat`**
2. **Yes** барои Administrator
3. Агар WSL насб шуд → **PC restart**
4. Баъд аз restart → **`DEPLOY.bat`**-ро боз кунед
5. Username-и Docker Hub-ро ворид кунед
6. Render Dashboard → image-ро deploy кунед

---

## Қадамҳои Render (дастӣ)

1. https://dashboard.render.com
2. Сервиси **education-center** → Settings
3. Source → **Existing Image**
4. Image: `docker.io/USERNAME/education-center:latest`
5. **Manual Deploy**
6. Environment → `Jwt__Key` аз файли `.env`

---

## Санҷиш дар телефон

```
https://education-center-38sa.onrender.com/
https://education-center-38sa.onrender.com/admin/
https://education-center-38sa.onrender.com/health
```

Login: `owner` / `owner123`
