Запросы в PowerShell

```
# 1. Профиль без cookie -> 401
curl.exe -i "http://127.0.0.1:9999/user/profile"

# 2. Неверный пароль -> 401
curl.exe -i -X POST --data-urlencode "login=student" --data-urlencode "password=wrong" "http://127.0.0.1:9999/auth/login"

# 3. Успешный вход -> 200 и сохранение sessionId
curl.exe -i -c .\cookies.txt -X POST --data-urlencode "login=student" --data-urlencode "password=test123" "http://127.0.0.1:9999/auth/login"

# 4. Профиль после входа -> 200
curl.exe -i -b .\cookies.txt "http://127.0.0.1:9999/user/profile"

# 5. Выход -> удаление сеанса и затирание cookie
curl.exe -i -b .\cookies.txt -c .\cookies.txt -X POST "http://127.0.0.1:9999/auth/logout"

# 6. Повторный запрос профиля -> 401
curl.exe -i -b .\cookies.txt "http://127.0.0.1:9999/user/profile"
```