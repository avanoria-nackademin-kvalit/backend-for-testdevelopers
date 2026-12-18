from typing import Annotated

from fastapi import APIRouter, Depends, Request, Response

from py_web_api.models.measurement import Measurement
from py_web_api.services.measurement_service import MeasurementService

router = APIRouter(prefix="/api/measurements/temperature")


async def get_service(request: Request) -> MeasurementService:
    return request.app.state.measurement_service


Service = Annotated[MeasurementService, Depends(get_service)]


@router.post("", status_code=201, response_class=Response)
async def add_temperature_measurement(measurement: Measurement, service: Service) -> Response:
    status = service.add_temperature_measurement(measurement)
    return Response(status_code=201 if status == 201 else 400)


@router.get("")
async def get_temperature_history(service: Service) -> list[Measurement]:
    return service.get_temperature_history()


@router.get("/latest", response_model=Measurement, responses={404: {"description": "Not found"}})
async def get_latest_temperature(service: Service) -> Measurement | Response:
    status, latest = service.get_latest_temperature()
    if status != 200 or latest is None:
        return Response(status_code=404)
    return latest
