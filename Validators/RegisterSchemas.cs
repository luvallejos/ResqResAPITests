using Newtonsoft.Json.Schema;

namespace ResqResAPITests.Validators
{
    public static class RegisterSchemas
    {
        // 200 / 201 - Success
        public static readonly JSchema Success = JSchema.Parse(@"
        {
          'type': 'object',
          'required': ['id', 'token'],
          'properties': {
            'id': {
              'type': 'integer',
              'minLength': 1
            },
            'token': {
              'type': 'string',
              'minLength': 1
            }
          },
          'additionalProperties': true
        }");


        // 400 - Bad request or validation error
        public static readonly JSchema ValidationError400 = JSchema.Parse(@"
        {
          'type': 'object',
          'required': ['error'],
          'properties': {
            'error': {
              'type': 'string'
            },
            'details': {
              'type': 'string',
              'items': {
                'type': 'object',
                'required': ['field', 'message'],
                'properties': {
                  'field': { 'type': 'string' },
                  'message': { 'type': 'string' }
                },
                'additionalProperties': true
              }
            }
          },
          'additionalProperties': true
        }");

        // 401 - Unauthorized
        public static readonly JSchema Unauthorized401 = JSchema.Parse(@"
        {
          'type': 'object',
          'required': ['error', 'message'],
          'properties': {
            'error': {
              'type': 'string'
            },
            'message': {
              'type': 'string'
            }
          },
          'additionalProperties': true
        }");
    }
}
