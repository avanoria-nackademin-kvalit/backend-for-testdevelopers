from unittest import IsolatedAsyncioTestCase
from httpx import AsyncClient, ASGITransport

from py_web_api.main import create_app

class ApiTestBase(IsolatedAsyncioTestCase):
    async def asyncSetUp(self) -> None:
        app = create_app()
        self.client = await self.enterAsyncContext(
            AsyncClient(transport=ASGITransport(app=app), base_url="http://localhost")
        )