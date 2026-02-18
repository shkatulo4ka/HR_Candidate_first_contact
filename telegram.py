from telethon import TelegramClient
import asyncio

async def send_message():
    # ЗАМЕНИТЕ эти данные на свои из https://my.telegram.org/
    api_id = 29481686  # число, не строка
    api_hash = '61a6919f0d5aa4665a835db901d3505e'
    
    async with TelegramClient('session_name', api_id, api_hash) as client:
        # Авторизация (выполнится только при первом запуске)
        await client.start()
        
        # Отправка сообщения (замените на реальный username или ID)
        await client.send_message('LUN0Ro', 'your message')
        print("Сообщение отправлено!")

# Запуск
if __name__ == '__main__':
    asyncio.run(send_message())