import { Box, Paper, Typography, TextField, Button, Link } from '@mui/material'
import { Formik, Form, Field } from 'formik'
import * as Yup from 'yup'
import { useAppDispatch } from '../../../app/store'
import { setCredentials } from '../store/authSlice'
import { login } from '../api/authApi'
import { useNavigate, Link as RouterLink } from 'react-router-dom'

const LoginSchema = Yup.object().shape({
  email: Yup.string().email('Invalid email').required('Required'),
  password: Yup.string().required('Required'),
})

export const LoginPage = () => {
  const dispatch = useAppDispatch()
  const navigate = useNavigate()

  return (
    <Box
      display="flex"
      justifyContent="center"
      alignItems="center"
      minHeight="100vh"
      sx={{ backgroundColor: '#f5f5f5' }}
    >
      <Paper sx={{ p: 4, width: 400 }}>
        <Typography variant="h5" mb={2} textAlign="center">
          CRM System Login
        </Typography>
        <Formik
          initialValues={{ email: '', password: '' }}
          validationSchema={LoginSchema}
          onSubmit={async (values, { setSubmitting, setErrors }) => {
            try {
              const response = await login(values.email, values.password)
              if (response.success && response.data) {
                dispatch(setCredentials(response.data))
                navigate('/customers')
              } else {
                setErrors({ password: response.message || 'Invalid credentials' })
              }
            } catch (err: any) {
              setErrors({ password: 'Invalid credentials' })
            } finally {
              setSubmitting(false)
            }
          }}
        >
          {({ errors, touched, handleChange, isSubmitting }) => (
            <Form>
              <Field
                as={TextField}
                fullWidth
                label="Email"
                name="email"
                margin="normal"
                onChange={handleChange}
                error={!!errors.email && !!touched.email}
                helperText={touched.email && errors.email}
              />
              <Field
                as={TextField}
                fullWidth
                label="Password"
                type="password"
                name="password"
                margin="normal"
                onChange={handleChange}
                error={!!errors.password && !!touched.password}
                helperText={touched.password && errors.password}
              />
              <Button
                type="submit"
                fullWidth
                variant="contained"
                sx={{ mt: 2 }}
                disabled={isSubmitting}
              >
                Login
              </Button>
              <Box mt={2} textAlign="center">
                <Typography variant="body2">
                  Don't have an account?{' '}
                  <Link component={RouterLink} to="/register">
                    Register
                  </Link>
                </Typography>
              </Box>
            </Form>
          )}
        </Formik>
      </Paper>
    </Box>
  )
}
