from fastapi import FastAPI, Request, Response
from fastapi.exceptions import RequestValidationError

from py_web_api.endpoints.api_endpoints import router
from py_web_api.services.measurement_service import MeasurementService


async def bad_request(request: Request, exc: RequestValidationError) -> Response:
    return Response(status_code=400)


def create_app() -> FastAPI:
    app = FastAPI(title="Temperature API")
    app.state.measurement_service = MeasurementService()
    app.add_exception_handler(RequestValidationError, bad_request)
    app.include_router(router)
    return app
